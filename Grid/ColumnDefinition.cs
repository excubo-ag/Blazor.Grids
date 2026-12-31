using Microsoft.AspNetCore.Components;

namespace Excubo.Blazor.Grids
{
    public class ColumnDefinition : ComponentBase
    {
        [CascadingParameter] public Grid Grid { get; set; }
        [Parameter] public string Width { get; set; } = "auto";
        private int? column_index;
        private string prev_width;
        protected override void OnParametersSet()
        {
            if (column_index == null)
            {
                System.Diagnostics.Debug.Assert(Grid != null);
                column_index = Grid.Add(this);
                prev_width = Width;
            }
            else if (prev_width != Width)
            {
                prev_width = Width;
                Grid?.ReRenderSelfButNoChild();
            }
            base.OnParametersSet();
        }
        protected override bool ShouldRender() => false;
    }
}