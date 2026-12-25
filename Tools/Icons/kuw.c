// painted finish: 8-way Kuwahara on RGB24, stdin to stdout
#include <stdio.h>
#include <stdlib.h>
#include <math.h>
int main(int c,char**v){int W=atoi(v[1]),H=atoi(v[2]),R=atoi(v[3]);unsigned char*a=malloc(W*H*3),*o=malloc(W*H*3);fread(a,1,W*H*3,stdin);
#pragma omp parallel for
for(int y=0;y<H;y++)for(int x=0;x<W;x++){float bs[8]={0},m[8][3]={{0}},q[8]={0},n[8]={0};for(int j=-R;j<=R;j++)for(int i=-R;i<=R;i++){float d2=i*i+j*j;if(d2>R*R)continue;int X=x+i<0?0:x+i>=W?W-1:x+i,Y=y+j<0?0:y+j>=H?H-1:y+j;unsigned char*p=a+(Y*W+X)*3;float l=.3f*p[0]+.59f*p[1]+.11f*p[2];float w=1;int s0=0,s1=8;if(d2>0){float t=atan2f(j,i)*1.2732395f;s0=(int)floorf(t+.5f);s0=(s0+8)&7;s1=s0+1;}for(int s=s0;s<s1;s++){n[s]+=w;q[s]+=l*l*w;m[s][0]+=p[0]*w;m[s][1]+=p[1]*w;m[s][2]+=p[2]*w;}}
float ws=0,r[3]={0};for(int s=0;s<8;s++){float l=(.3f*m[s][0]+.59f*m[s][1]+.11f*m[s][2])/n[s],vv=q[s]/n[s]-l*l;if(vv<0)vv=0;float w=1/(1+powf(vv*.12f,4));w+=1e-9f;ws+=w;for(int k=0;k<3;k++)r[k]+=m[s][k]/n[s]*w;}for(int k=0;k<3;k++){float t=r[k]/ws;o[(y*W+x)*3+k]=t<0?0:t>255?255:t;}}
fwrite(o,1,W*H*3,stdout);}
