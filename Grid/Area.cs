using Microsoft.AspNetCore.Components;
using System;

namespace Excubo.Blazor.Grids
{
    public class Area : ComponentBase, IDisposable
    {
        [Parameter] public string Name { get; set; }
        [Parameter] public int Row { get; set; }
        [Parameter] public int RowSpan { get; set; }
        internal int ActualRowSpan => Math.Max(1, RowSpan);
        [Parameter] public int Column { get; set; }
        [Parameter] public int ColumnSpan { get; set; }
        internal int ActualColumnSpan => Math.Max(1, ColumnSpan);
        [CascadingParameter] public Grid Grid { get; set; }
        private bool initialized;
        private (string Name, int Row, int RowSpan, int Column, int ColumnSpan) prev_state;
        protected override void OnParametersSet()
        {
            System.Diagnostics.Debug.Assert(Grid != null);
            Grid.Add(this);
            var current = (Name, Row, RowSpan, Column, ColumnSpan);
            if (initialized && current != prev_state)
            {
                Grid.UpdateArea();
            }
            prev_state = current;
            initialized = true;
            base.OnParametersSet();
        }
        public void Dispose()
        {
            Grid?.Remove(this);
        }
    }
}