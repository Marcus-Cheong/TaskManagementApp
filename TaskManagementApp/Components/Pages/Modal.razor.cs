using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace TaskManagementApp.Components.Pages
{
    public partial class Modal
    {
        [Parameter]
        public string Title { get; set; } = string.Empty;
        [Parameter]
        public RenderFragment? ChildContent { get; set; }
        [Parameter]
        public EventCallback OnClose { get; set; }

        private bool isVisible = false;

        public void Show()
        {
            isVisible = true;
        }

        public async void Close()
        {
            isVisible = false;
            await OnClose.InvokeAsync();
        }
    }
}