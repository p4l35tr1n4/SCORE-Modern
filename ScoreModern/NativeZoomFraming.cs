using System;using System.Collections.Generic;using System.Linq;using System.Drawing;using System.Windows.Forms;
namespace ScoreModern {
 public static class NativeZoomFraming {
  static bool fullPage=NativeSettings.Read("zoom-framing")=="full-page";
  static bool helpDefaults=NativeSettings.Read("zoom-command-defaults")=="toms";
  public static bool HelpDefaults{get{return !NativeScoreBehaviour.Enabled&&helpDefaults;}}
  internal static void SetDefinitions(bool help,bool save){helpDefaults=help;if(save)NativeSettings.WriteAllText("zoom-command-defaults",help?"toms":"executable");}
  public static bool Dos{get{return NativeScoreBehaviour.Enabled||!fullPage;}}
  internal static void Set(bool dos,bool save){fullPage=!dos;if(save)NativeSettings.WriteAllText("zoom-framing",dos?"dos":"full-page");foreach(Form form in Application.OpenForms){var editor=form as Editor;if(editor!=null)editor.RefreshZoomFraming();}}
  internal static void AddMenu(ContextMenuStrip menu){var dos=new ToolStripMenuItem("Z/ZZ framing: original DOS viewport (hi-res supported)");var page=new ToolStripMenuItem("Z/ZZ framing: full page with SCORE zoom/pan amounts");dos.Click+=(s,e)=>Set(true,true);page.Click+=(s,e)=>Set(false,true);menu.Items.Add(dos);menu.Items.Add(page);var measured=new ToolStripMenuItem("Z/ZZ defaults: executable (Z retains zoom, ZZ uses 2)");var help=new ToolStripMenuItem("Z/ZZ defaults: Tom's Help (Z resets to 1, ZZ uses 3)");measured.Click+=(s,e)=>SetDefinitions(false,true);help.Click+=(s,e)=>SetDefinitions(true,true);menu.Items.Add(measured);menu.Items.Add(help);menu.Opening+=(s,e)=>{dos.Checked=Dos;page.Checked=!Dos;page.Enabled=!NativeScoreBehaviour.Enabled;measured.Checked=!HelpDefaults;help.Checked=HelpDefaults;help.Enabled=!NativeScoreBehaviour.Enabled;};}
 }
 public sealed partial class Canvas {
  internal Func<Item,Point?> RetainedItemCenter;
  internal bool OriginalZoomFrame,HasZoomCommand,Scor4Interface,Scor4LiteralZoom;
  internal bool UsesOriginalZoomFrame{get{return OriginalZoomFrame&&!NativeNotationView.IsDosViewport;}}
  internal void LayoutOriginalZoomFrame(){if(!UsesOriginalZoomFrame||PageDocument==null||Parent==null)return;float fit=Math.Min(Parent.ClientSize.Width/640f,Parent.ClientSize.Height/365f);if(fit<=0)return;Zoom=fit*30/(NativeDosViewport.Divisor*DisplayDpi);CropTop=0;CameraOffset=new PointF(NativeDosViewport.OriginX*NativeDosViewport.Divisor/30f-PageDocument.Projection.OffsetX,(NativeDosViewport.OriginY-97)*NativeDosViewport.Divisor/30f-PageDocument.Projection.OffsetY);}
 }
 public sealed partial class Editor {
  internal void RefreshZoomFraming(){if(canvas.HasZoomCommand){canvas.OriginalZoomFrame=NativeZoomFraming.Dos;if(canvas.OriginalZoomFrame){viewport.AutoScrollMinSize=Size.Empty;viewport.AutoScrollPosition=Point.Empty;canvas.LayoutScore();}else if(!NativeNotationView.IsDosViewport)ApplyScrollableCamera(canvas.CameraOffset);else canvas.LayoutScore();}UpdateClassic();}
  void CentreGraphics(IEnumerable<Item> items,bool onlyIfClipped=false){
   if(canvas.PageDocument==null||viewport.ClientSize.Width<=0||viewport.ClientSize.Height<=0)return;
   bool dos=NativeNotationView.IsDosViewport;
   RectangleF bounds=RectangleF.Empty;
   foreach(var item in items){
    RectangleF box;
    if(dos||!canvas.ItemBounds.TryGetValue(item,out box)||box.IsEmpty){
     if(!canvas.PageDocument.Contexts.ContainsKey(item))continue;
     var position=canvas.Position(item);
     box=new RectangleF(position.X-.5f,position.Y-.5f,1,1);
    }
    bounds=bounds.IsEmpty?box:RectangleF.Union(bounds,box);
   }
   if(bounds.IsEmpty)return;
   float scale=canvas.RenderScale;
   if(scale<=0)return;
   bool original=canvas.UsesOriginalZoomFrame;
   var origin=dos?PointF.Empty:canvas.ScreenOrigin;
   var camera=dos?PointF.Empty:canvas.CameraOffset;
   var scroll=dos||original?Point.Empty:viewport.AutoScrollPosition;
   var visible=new RectangleF(0,dos?Math.Max(0,(canvas.DosClipTop-97)*scale-canvas.CropTop):0,
    Math.Min(viewport.ClientSize.Width,dos||original?canvas.ViewWidth*scale:viewport.ClientSize.Width),
    viewport.ClientSize.Height);
   if(dos||original)visible.Height=Math.Min(visible.Height,canvas.ViewHeight*scale-canvas.CropTop)-visible.Top;
   if(visible.Width<=0||visible.Height<=0)return;
   var shown=new RectangleF((bounds.X+origin.X+camera.X)*scale+scroll.X,
    (bounds.Y+origin.Y+camera.Y)*scale+scroll.Y-canvas.CropTop,bounds.Width*scale,bounds.Height*scale);
   if(onlyIfClipped&&visible.Contains(shown))return;
   float dx=(visible.X+(visible.Width-shown.Width)/2-shown.X)/scale;
   float dy=(visible.Y+(visible.Height-shown.Height)/2-shown.Y)/scale;
   fitting=false;
   if(dos||original){
    float units=dos?1:30f/NativeDosViewport.Divisor;
    NativeDosViewport.ShiftFocus(dx*units,dy*units);
    canvas.LayoutScore();
   }else{
    ApplyScrollableCamera(new PointF(camera.X+scroll.X/scale+dx,camera.Y+scroll.Y/scale+dy));
   }
   canvas.Invalidate();
  }
  void CentreZoomFocus(){
   if(canvas.Selected!=null)CentreGraphics(new[]{canvas.Selected});
   else if(score!=null)CentreGraphics(score.Items.Where(item=>!canvas.DisplayHidden(item)),true);
  }
  void FitWorkspaceGraphics(){Fit();if(canvas.Selected!=null)CentreGraphics(new[]{canvas.Selected});}
  bool ExecuteCrossViewZoom(string verb,string rest){
   bool pan=verb=="ZL"||verb=="ZR"||verb=="ZU"||verb=="ZD";
   if(NativeNotationView.IsDosViewport||!(verb=="Z"||verb=="ZZ"||pan))return false;
   if(mode==ScreenMode.Edit&&canvas.EditModified){Message("Viewport command ignored while item parameters are changed; commit or abort first.");return true;}
   bool retainScor4Frame=pan&&canvas.Scor4LiteralZoom;
   ApplyMouseCamera(()=>{
    if(!NativeDosViewport.CenteringCommand(canvas,verb,rest))NativeDosViewport.Command(canvas,verb,rest);
    if(pan){
     canvas.Scor4LiteralZoom=retainScor4Frame;
     NativeDosViewport.RevealActive(canvas);
    }
   });
   if(!pan)CentreZoomFocus();
   return true;
  }
 }
}
