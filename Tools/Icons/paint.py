import cv2,numpy as np,subprocess,glob,os,sys
os.makedirs('/tmp/st2',exist_ok=True)
for f in sorted(glob.glob('/tmp/st/*.png')):
    a=cv2.imread(f)[:,:,:3]; h,w=a.shape[:2]; b=np.frombuffer(subprocess.run(['/tmp/kuw',str(w),str(h),'4'],input=a[:,:,::-1].tobytes(),capture_output=True).stdout,np.uint8).reshape(h,w,3)[:,:,::-1]
    d=cv2.addWeighted(b,1.35,cv2.GaussianBlur(b,(0,0),2),-.35,0); n=cv2.randn(np.zeros((h//2,w//2),np.int16),0,9).astype(np.float32); n=cv2.resize(cv2.GaussianBlur(n,(0,0),1),(w,h)); d=np.clip(d.astype(np.float32)+n[...,None],0,255).astype(np.uint8)
    cv2.imwrite('/tmp/st2/'+os.path.basename(f)[:-4]+'.jpg',d,[1,88])
fs=sorted(glob.glob('/tmp/st2/*.jpg')); T=[cv2.resize(cv2.imread(f),(640,360),interpolation=cv2.INTER_AREA) for f in fs]
while len(T)%3: T.append(np.zeros_like(T[0]))
cv2.imwrite('/tmp/story_sheet.jpg',np.vstack([np.hstack(T[i:i+3]) for i in range(0,len(T),3)]),[1,88]); print([os.path.basename(f) for f in fs])
