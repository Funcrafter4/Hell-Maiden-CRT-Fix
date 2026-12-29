using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
public static class HMCRT {
 static Texture2D probe;
 static byte[] pixels=new byte[160*90];
 static int owner,source;
 static long last;
 static float due;
 static BorderTracker tracker;
 static bool failed;
 static Rect Adaptive(VideoPlayer player, Texture tex){
  if(!tex || failed) return new Rect(0,0,1,1);
  long frame=player.frame;
  if(tracker==null || owner!=player.GetInstanceID() || source!=tex.GetInstanceID() || frame<last){
   tracker=new BorderTracker();owner=player.GetInstanceID();source=tex.GetInstanceID();due=0;
  }
  last=frame;
  if(Time.unscaledTime>=due){
   due=Time.unscaledTime+.08f;
   RenderTexture prev=RenderTexture.active,tmp=null;
   try{
    if(!probe) probe=new Texture2D(160,90,TextureFormat.RGBA32,false);
    tmp=RenderTexture.GetTemporary(160,90,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
    Graphics.Blit(tex,tmp);
    RenderTexture.active=tmp;
    probe.ReadPixels(new Rect(0,0,160,90),0,0,false);
    Color32[] c=probe.GetPixels32();
    for(int i=0;i<c.Length;i++) pixels[i]=System.Math.Max(c[i].r,System.Math.Max(c[i].g,c[i].b));
    tracker.Sample(pixels);
   }catch(System.Exception e){
    failed=true;Debug.LogWarning("HMCRT Adaptive unavailable: "+e.Message);
    return new Rect(0,0,1,1);
   }finally{
    RenderTexture.active=prev;
    if(tmp) RenderTexture.ReleaseTemporary(tmp);
   }
  }
  float x=tracker.X/160f,y=tracker.Y/90f;
  return new Rect(x,y,1-2*x,1-2*y);
 }
 public static void Fit(RawImage image,VideoPlayer video,int mode) {
  bool bars=mode==1;
  if(!video || !video.isPlaying || Screen.width*3!=Screen.height*4) return;
  if(!image || !image.isActiveAndEnabled) {
   if(video.renderMode==VideoRenderMode.CameraNearPlane || video.renderMode==VideoRenderMode.CameraFarPlane)
    video.aspectRatio=bars?VideoAspectRatio.FitInside:VideoAspectRatio.Stretch;
   return;
  }
  var rt=image.rectTransform;
  if(!rt.parent || !image.canvas) return;
  var root=image.canvas.rootCanvas;
  if(root.renderMode==RenderMode.WorldSpace) return;
  var fit=image.GetComponent<AspectRatioFitter>();
  if(fit && fit.enabled) fit.enabled=false;
  RectTransform canvas=(RectTransform)root.transform;
  Rect area=canvas.rect;
  float aspect=video.height>0 ? (float)video.width/video.height : 16f/9f;
  float w=area.width,h=area.height;
  if(bars && aspect>0){ w=Mathf.Min(w,h*aspect); h=w/aspect; }
  var parent=rt.parent;
  Vector3 lo=parent.InverseTransformPoint(canvas.TransformPoint(area.center-new Vector2(w,h)*0.5f));
  Vector3 hi=parent.InverseTransformPoint(canvas.TransformPoint(area.center+new Vector2(w,h)*0.5f));
  rt.localScale=Vector3.one;
  rt.pivot=new Vector2(.5f,.5f);
  rt.anchorMin=rt.anchorMax=rt.pivot;
  rt.sizeDelta=(Vector2)(hi-lo);
  rt.localPosition=(lo+hi)*.5f;
  image.uvRect=mode==2?Adaptive(video,image.texture):new Rect(0,0,1,1);
  Transform bg=rt.Find("HMCRT Matte");
  if(!bg && bars){
   var go=new GameObject("HMCRT Matte",typeof(RectTransform),typeof(Image));
   bg=go.transform; bg.SetParent(rt,false);
   Image black=go.GetComponent<Image>();black.color=Color.black;black.raycastTarget=false;
  }
  if(bg){
   RectTransform bar=(RectTransform)bg;
   bar.anchorMin=bar.anchorMax=new Vector2(.5f,1);
   bar.pivot=new Vector2(.5f,0);
   bar.anchoredPosition=Vector2.zero;
   bar.sizeDelta=new Vector2(rt.rect.width,Mathf.Max(0,rt.rect.height*(area.height/h-1)*.5f));
   Transform other=rt.Find("HMCRT Bottom");
   if(!other){other=Object.Instantiate(bg,rt,false);other.name="HMCRT Bottom";}
   RectTransform bottom=(RectTransform)other;
   bottom.anchorMin=bottom.anchorMax=new Vector2(.5f,0);
   bottom.pivot=new Vector2(.5f,1);bottom.anchoredPosition=Vector2.zero;bottom.sizeDelta=bar.sizeDelta;
  }
 }
}

