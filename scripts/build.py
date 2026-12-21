import json,os,re,sys,subprocess,tempfile,zipfile,hashlib,shutil
from pathlib import Path
root=Path(__file__).resolve().parents[1]/'assets'
def require(ok,msg):
    if not ok: raise ValueError(msg)
def color(c):
    require(isinstance(c,str) and re.fullmatch('#[0-9a-fA-F]{6}',c),'expected #RRGGBB')
    return 'new SolidBrush(Color.FromArgb('+','.join(str(int(c[i:i+2],16)) for i in [1,3,5])+'))'
def generate(d):
    name=d['name'];uid=d['id']
    require(re.fullmatch('[A-Za-z0-9][A-Za-z0-9_-]{3,35}',uid),'use an anonymous ID')
    require(0<len(name)<=20 and all(c.isalnum() or c in ' ·_-' for c in name) and name.strip(),'invalid pet name')
    colors='fur stripe ginger pawColor tip bib nose iris ear'.split()
    flags='bands blaze moustache tabby rim floppy'.split()
    def dark(c):
        return sum(int(c[i:i+2],16)*w for i,w in [(1,299),(3,587),(5,114)])<82000
    color(d['fur'])
    d=dict(d)
    model=d.pop('model','classic')
    require(model in ('classic','ragdoll','fold','british','siamese','corgi','shiba','golden','poodle'),'unsupported model')
    require(model=='classic' or not d['floppy'],'custom models have their own ear shape, set floppy=false')
    d.setdefault('tailBase',d['fur'])
    d.setdefault('whiskerColor','#F8F2E0')
    colors.extend(['tailBase','whiskerColor'])
    d.setdefault('inner' ,'#EAA69A')
    d.setdefault('snout',d['bib'])
    colors.extend(['inner','snout'])
    deep=dark(d['fur'])
    for k,v in dict(lightEyes=deep,lightMouth=deep and not d['blaze'] and not d['marks'],socks=False,slit=False,whiskers=False,tongue=False).items():
        flags.append(k)
        d.setdefault(k,v)
    d.setdefault('pads','#FA8072')
    colors.append('pads')
    require(set(d)==set(colors+flags+['id','name','marks']),'unexpected or missing fields')
    palette='static Brush '+','.join(k+'='+color(d[k]) for k in colors)+';'
    require(all(type(d[k]) is bool for k in flags),'boolean expected')
    palette+='static bool '+','.join(k+'='+str(d[k]).lower() for k in flags)+';'
    palette+='static string model="'+model+'";'
    marks=[]
    require(isinstance(d['marks'],list) and len(d['marks'])<=32,'max 32 marks')
    for c,*coords in d['marks']:
        require(all(type(v) is int and -350<=v<=350 for v in coords),'bad coordinate')
        require(len(coords)==4 or (8<=len(coords)<=62 and len(coords)%6==2),'expected ellipse or cubic')
        args=','.join(map(str,coords))
        op='dot(g,patch,' if len(coords)==4 else 'shape(g,patch,null,'
        if len(coords)==4:require(min(coords[-2:])>0,'radii must be positive')
        marks.append('using(var patch='+color(c)+'){'+op+args+');}')
    if d['lightEyes'] and not d['rim']:
        print('Note: enabling iris for dark eye area')
        palette=palette.replace('rim=false','rim=true')
    s=(root/'Pet.cs').read_text('utf-8-sig')
    for k,v in {'NAME':name,'ID':uid,'PALETTE':palette,'MARKS':'\n'.join(marks)}.items():s=s.replace('@'+k+'@',v)
    return s
def main():
    config=Path(sys.argv[1]);out=Path(sys.argv[2]).resolve()
    d=json.loads(config.read_text('utf-8-sig'));s=generate(d)
    uid=d['id'];name=d['name']
    require(not out.exists(),'choose a new output directory for each revision')
    csc=Path(os.environ['WINDIR'])/'Microsoft.NET'/'Framework64'/'v4.0.30319'/'csc.exe'
    require(csc.is_file(),'missing Windows .NET Framework compiler')
    out.parent.mkdir(parents=True,exist_ok=True)
    with tempfile.TemporaryDirectory(dir=config.resolve().parent) as tmp:
        t=Path(tmp);f=t/'work';f.mkdir()
        (t/'Pet.cs').write_text(s,'utf-8-sig')
        exe='DesktopPet.exe'
        subprocess.run([str(csc),'/nologo','/target:winexe','/optimize+','/out:'+exe,'Pet.cs'],cwd=t,check=True,timeout=90)
        result=subprocess.run([str(t/exe),'--verify-'+uid],cwd=t,timeout=60)
        if result.returncode:
            raise RuntimeError((f/'error.txt').read_text() if (f/'error.txt').exists() else 'check '+str(result.returncode))
        shots=['idle','love','sleep','combo','new','end','pad','rest','small','ears']
        for k in shots:
            data=(f/(k+'.png')).read_bytes()
            require(data.startswith(b'\x89PNG') and int.from_bytes(data[16:20],'big')==(240 if k=='small' else 560),'invalid preview')
        guide=f"""《{name}的桌面小窝》  |  Windows 交互桌宠

解压到普通文件夹，双击 DesktopPet.exe。仅适用于 Windows 桌面和 .NET Framework 4.x。无需联网或管理员权限。程序未做数字签名，如出现系统提示，请先核实来源，有疑问联系卖家，不要关闭安全保护。

拖动身体移动，轻点头部摸摸它。滚轮缩放，右键可设置宽度、不透明度、置顶、锁定、动作及睡眠时间。默认空闲 3 分钟睡觉。右键选择“退出{name}”即可关闭。

键鼠提示
为同步动画，运行时会在其他程序获得焦点时读取按键状态、鼠标位置和系统空闲时间。按键会在画面上显示。不会保存或上传按键历史。输入密码、录屏或共享屏幕前，请先右键暂停键鼠反应或退出。键盘为常见 Windows 键位，部分特殊键和键盘布局可能不同。

卸载时退出并删除解压目录。若需清除偏好，在资源管理器地址栏输入 %LOCALAPPDATA%\\PetDesk_{uid}，仅删除其中 settings-v1.txt。
"""
        package=t/('DesktopPet-'+uid+'.zip')
        payload={exe:(t/exe).read_bytes(),'使用说明.txt':guide.encode('utf-8-sig'),'预览.png':(f/'idle.png').read_bytes(),'LICENSE.txt':(root/'LICENSE.txt').read_bytes()}
        with zipfile.ZipFile(package,'w',zipfile.ZIP_DEFLATED) as z:
            for key,data in payload.items():z.writestr(key,data)
        with zipfile.ZipFile(package) as z:
            require(set(z.namelist())==set(payload) and all(z.read(k)==v for k,v in payload.items()),'zip mismatch')
        out.mkdir()
        for k in shots:shutil.copy(f/(k+'.png'),out)
        shutil.copy(package,out)
        digest=hashlib.sha256(package.read_bytes()).hexdigest()
        (out/'qa.txt').write_text('PASS simulated input, idle, affection, preferences, scale, resize cancellation, ZIP integrity\nSHA256 '+digest+'  '+package.name,'utf-8')
        print(out/package.name)
if __name__=='__main__':main()
