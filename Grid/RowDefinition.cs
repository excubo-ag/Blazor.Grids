using Microsoft.AspNetCore.Components;

namespace Excubo.Blazor.Grids
{
    public class RowDefinition : ComponentBase
    {
        [CascadingParameter] public Grid Grid { get; set; }
        [Parameter] public string Height { get; set; } = "auto";
        private int? row_index;
        private string prev_height;
        protected override void OnParametersSet()
        {
            if (row_index == null)
            {
                System.Diagnostics.Debug.Assert(Grid != null);
                row_index = Grid.Add(this);
                prev_height = Height;
            }
            else if (prev_height != Height)
            {
                prev_height = Height;
                Grid?.ReRenderSelfButNoChild();
            }
            base.OnParametersSet();
        }
        protected override bool ShouldRender() => false;
    }
}