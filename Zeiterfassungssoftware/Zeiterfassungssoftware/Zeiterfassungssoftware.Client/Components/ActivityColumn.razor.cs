using Microsoft.AspNetCore.Components;
using Zeiterfassungssoftware.SharedData.Activities;

namespace Zeiterfassungssoftware.Client.Components
{
    public partial class ActivityColumn : IDisposable
    {
        [Parameter]
        public string Title { get; set; } = string.Empty;

        [Parameter]
        public bool UseTitles { get; set; }

        private Guid? SelectedId { get; set; }
        private Guid? EditingId { get; set; }
        private string EditingValue { get; set; } = string.Empty;
        private Timer? Timer { get; set; }

        protected override void OnInitialized()
        {
            Timer = new Timer(UpdateTimer, null, 0, 200);
        }

        public void UpdateTimer(object? state)
        {
            InvokeAsync(StateHasChanged);
        }

        private List<ActivityDto> GetEntries()
        {
            IEnumerable<ActivityDto> entries;

            if (UseTitles)
            {
                entries = ActivitySource.GetTitles();
            }
            else
            {
                entries = ActivitySource.GetDescriptions();
            }

            return entries.OrderByDescending(e => e.Favorite).ThenBy(e => e.Value, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        private void Delete(ActivityDto entry)
        {
            if (entry is ActivityDescriptionDto description)
            {
                ActivitySource.DeleteDescription(description.Id);
            }
            else if (entry is ActivityTitleDto title)
            {
                ActivitySource.DeleteTitle(title.Id);
            }
        }

        private void Edit(ActivityDto entry)
        {

            if (EditingId is null)
            {
                EditingId = entry.Id;
                EditingValue = entry.Value;
                return;
            }

            entry.Value = EditingValue;
            Update(entry);
            EditingId = null;
        }


        private void Favorize(ActivityDto entry)
        {
            entry.Favorite = !entry.Favorite;
            Update(entry);
        }

        private void Update(ActivityDto entry)
        {
            if (entry is ActivityTitleDto title)
            {
                ActivitySource.UpdateTitle(title.Id, title);
            }
            else if (entry is ActivityDescriptionDto description)
            {
                ActivitySource.UpdateDescription(description.Id, description);
            }
        }

        void IDisposable.Dispose()
        {
            Timer?.Dispose();
        }

    }
}