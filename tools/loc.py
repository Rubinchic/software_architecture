# Підрахунок файлів і непорожніх рядків коду за модулями та шарами (для аналізу архітектури)
import os,collections,sys
rows=collections.defaultdict(lambda:[0,0])
for root,_,fs in os.walk("src"):
    if "/bin" in root or "/obj" in root: continue
    for f in fs:
        if not f.endswith(".cs"): continue
        p=os.path.join(root,f); n=sum(1 for l in open(p,encoding="utf-8-sig") if l.strip())
        layer=p.split("/")[1].replace("Library.","")
        ctx="Catalog" if "/Catalog" in p else "Lending" if "/Lending" in p else "Reporting" if "Reporting" in p else "Notifications" if "Notification" in p else "спільне"
        rows[(ctx,layer)][0]+=1; rows[(ctx,layer)][1]+=n
print(f"{'Модуль':<15}{'Шар':<16}{'Файлів':>7}{'Рядків':>8}")
tf=tl=0
for k in sorted(rows):
    print(f"{k[0]:<15}{k[1]:<16}{rows[k][0]:>7}{rows[k][1]:>8}"); tf+=rows[k][0]; tl+=rows[k][1]
print(f"{'Разом':<31}{tf:>7}{tl:>8}")
