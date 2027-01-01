using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace Excubo.Blazor.Grids.__Internal
{
    public partial class Header
    {
        [CascadingParameter] public Element Element { get; set; }
        [Parameter] public string Title { get; set; }

        [Parameter] public RenderFragment<string> ChildContent { get; set; }

        private bool render_required = true;
        private bool active;
        private bool initializing;
        protected override bool ShouldRender()
        {
            if (!render_required)
            {
                render_required = true;
                return false;
            }
            return base.ShouldRender();
        }
        internal async Task MovingAsync(MouseEventArgs e)
        {
            render_required = false;
            if (active && e.Buttons == 1)
            {
                await MoveElementAsync(e);
            }
            else if (active)
            {
                active = false;
                start_position = null;
                Element.Grid.MovingIndicatorOverlay.Release();
            }
        }
        private async Task MouseDownAsync(MouseEventArgs e)
        {
            render_required = false;
            if (e.Buttons == 1)
            {
                active = true;
                await MoveElementAsync(e);
            }
        }
        internal Task MouseUpAsync(MouseEventArgs e)
        {
            render_required = false;
            active = false;
            start_position = null;
            Element.Grid.MovingIndicatorOverlay.Release();
            return Task.CompletedTask;
        }
        private (double X, double Y)? start_position;
        private (double Left, double Top) grid_position;
        private (double Left, double Top) element_position;
        private (double Width, double Height) element_dimension;
        private async Task MoveElementAsync(MouseEventArgs e)
        {
            if (start_position == null)
            {
                if (initializing)
                {
                    return;
                }
                initializing = true;
                try
                {
                    (grid_position.Left, grid_position.Top) = await js.GetPositionAsync(Element.Grid.Area);
                    (element_position.Left, element_position.Top) = await js.GetPositionAsync(Element.ElementContainer);
                    (element_dimension.Width, element_dimension.Height) = await js.GetDimensionAsync(Element.ElementContainer);
                    if (!active || element_dimension.Width <= 0 || element_dimension.Height <= 0)
                    {
                        return;
                    }
                    start_position = (X: e.ClientX, Y: e.ClientY); // setting this last assures that all other values are already set, which is important in the else branch.
                    Element.Grid.MovingIndicatorOverlay.SetSize(element_dimension.Width, element_dimension.Height);
                    Element.Grid.MovingIndicatorOverlay.Set(this);
                    Element.Grid.MovingIndicatorOverlay.SetPosition(element_position.Left, element_position.Top);
                }
                finally
                {
                    initializing = false;
                }
            }
            else
            {
                var overlay_x = element_position.Left + e.ClientX - start_position.Value.X;
                var overlay_y = element_position.Top + e.ClientY - start_position.Value.Y;
                Element.Grid.MovingIndicatorOverlay.SetPosition(overlay_x, overlay_y);
                var column_width = element_dimension.Width / Math.Max(1, Element.ActualColumnSpan);
                var row_height = element_dimension.Height / Math.Max(1, Element.ActualRowSpan);
                if (column_width <= 0 || row_height <= 0)
                {
                    return;
                }
                var width_ratio = (e.ClientX - start_position.Value.X) / column_width;
                var height_ratio = (e.ClientY - start_position.Value.Y) / row_height;
                var (move_down, move_up, move_right, move_left) = (width_ratio, height_ratio).GetRequiredChanges(stronger_threshold: 0.9, weaker_threshold: 0.5);
                static Func<Task> PerformAsync(Func<Task> action) => action;
                await PerformAsync(Element.MoveDownAsync).If(move_down);
                await PerformAsync(Element.MoveUpAsync).If(move_up);
                await PerformAsync(Element.MoveRightAsync).If(move_right);
                await PerformAsync(Element.MoveLeftAsync).If(move_left);
                if (move_up || move_down || move_right || move_left)
                {
                    start_position = null;
                }
            }
        }
        [Inject] private IJSRuntime js { get; set; }
    }
}