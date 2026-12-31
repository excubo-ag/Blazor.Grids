using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace Excubo.Blazor.Grids.__Internal
{
    public partial class ResizeHandle
    {
        [CascadingParameter] public Element Element { get; set; }
        private bool render_required = true;
        private bool active;
        private bool initializing;
        private async Task MouseDownAsync(MouseEventArgs e)
        {
            render_required = false;
            if (e.Buttons == 1)
            {
                active = true;
                await ResizeAsync(e);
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
        internal async Task MouseMoveAsync(MouseEventArgs e)
        {
            render_required = false;
            if (active && e.Buttons == 1)
            {
                await ResizeAsync(e);
            }
            else if (active)
            {
                active = false;
                start_position = null;
                Element.Grid.MovingIndicatorOverlay.Release();
            }
        }
        private (double X, double Y)? start_position;
        private (double Left, double Top) grid_position;
        private (double Left, double Top) element_position;
        private (double Width, double Height) element_dimension;
        private async Task ResizeAsync(MouseEventArgs e)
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
                await ResizeImplAsync(e);
            }
        }
        private async Task ResizeImplAsync(MouseEventArgs e)
        {
            var overlay_x = element_dimension.Width + e.ClientX - start_position.Value.X;
            var overlay_y = element_dimension.Height + e.ClientY - start_position.Value.Y;
            Element.Grid.MovingIndicatorOverlay.SetSize(overlay_x, overlay_y);
            var column_width = element_dimension.Width / Math.Max(1, Element.ActualColumnSpan);
            var row_height = element_dimension.Height / Math.Max(1, Element.ActualRowSpan);
            if (column_width <= 0 || row_height <= 0)
            {
                return;
            }
            var width_ratio = (overlay_x - element_dimension.Width) / column_width;
            var height_ratio = (overlay_y - element_dimension.Height) / row_height;
            var (height_increase, height_decrease, width_increase, width_decrease) = (width_ratio, height_ratio).GetRequiredChanges(stronger_threshold: 0.875, weaker_threshold: 0.333);
            static Func<Task> Perform(Func<Task> action) => action;
            await Perform(Element.IncreaseHeightAsync).If(height_increase);
            await Perform(Element.DecreaseHeightAsync).If(height_decrease);
            await Perform(Element.IncreaseWidthAsync).If(width_increase);
            await Perform(Element.DecreaseWidthAsync).If(width_decrease);
            if (width_decrease || width_increase || height_increase || height_decrease)
            {
                start_position = null;
            }
        }
        protected override bool ShouldRender()
        {
            if (!render_required)
            {
                render_required = true;
                return false;
            }
            return base.ShouldRender();
        }
        [Inject] private IJSRuntime js { get; set; }
    }
}