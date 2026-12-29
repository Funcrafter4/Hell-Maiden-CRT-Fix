using UnityEngine;
public static class Loading31 {
 // Cover only the extra space outside the original artwork viewport.
 static void Matte(RectTransform parent, bool upper, float inset){
  string name=upper?"HMCRT Top":"HMCRT Bottom";
  var t=parent.Find(name) as RectTransform;
  if(!t){
   if(inset<=0)return;
   var obj=new GameObject(name,typeof(RectTransform),typeof(UnityEngine.UI.Image));
   t=(RectTransform)obj.transform;
   t.SetParent(parent,false);
   var image=obj.GetComponent<UnityEngine.UI.Image>();
   image.raycastTarget=false;
   image.color=Color.black;
   float y=upper?1:0;
   t.anchorMin=new Vector2(0,y);
   t.anchorMax=new Vector2(1,y);
   t.pivot=new Vector2(.5f,1-y);
   t.anchoredPosition=Vector2.zero;
  }
  t.sizeDelta=new Vector2(0,Mathf.Max(0,inset));
 }
 public static void Fit(Component screen) {
  var canvas=screen.transform.Find("Canvas") as RectTransform;
  if(!canvas) return;
  var art=canvas.Find("Iluustration") as RectTransform;
  var up=canvas.Find("BorderUP") as RectTransform;
  var down=canvas.Find("BorderDOWN") as RectTransform;
  var overlay=canvas.Find("Image") as RectTransform;
  if(!art || !up || !down || !overlay || !art.Find("BG")) return;
  float w=canvas.rect.width,h=canvas.rect.height;
  if(w<=0 || h<=0) return;
  bool crt=Screen.width*3==Screen.height*4;
  if(!crt && !overlay.Find("HMCRT Top")) return;
  float scale=crt?w/3840f:1f;
  float inset=crt?(h-2160f*scale)*.5f:0;
  // Reapply from authored dimensions, never multiply the previous scale.
  art.localScale=new Vector3(scale,scale,1);
  art.anchoredPosition=new Vector2(0,117f*scale);
  up.sizeDelta=new Vector2(0,283.849f*scale);
  down.sizeDelta=new Vector2(0,355.413f*scale);
  up.anchoredPosition=new Vector2(0,-inset);
  down.anchoredPosition=new Vector2(0,inset);
  overlay.sizeDelta=new Vector2(0,-2*inset);
  Matte(overlay,true,inset);
  Matte(overlay,false,inset);
 }
}
