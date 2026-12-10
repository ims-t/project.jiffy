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

        private record Entry(string Key, string Value, bool Favorite, object Dto);

        private string SelectedKey { get; set; } = string.Empty;
        private string? EditingKey { get; set; }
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

        private List<Entry> GetEntries()
        {
            IEnumerable<Entry> entries;

            if (UseTitles)
            {
                entries = ActivitySource.GetTitles().Select(e => new Entry(e.Id.ToString(), e.Value, e.Favorite, e));
            }
            else
            {
                entries = ActivitySource.GetDescriptions().Select(e => new Entry(e.Id.ToString(), e.Value, e.Favorite, e));
            }

            return entries.OrderByDescending(e => e.Favorite).ThenBy(e => e.Value, StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        private void Delete(Entry entry)
        {
            if (entry.Dto is ActivityDescriptionDto Description)
            {
                ActivitySource.DeleteDescription(Description.Id);
            }
            else if (entry.Dto is ActivityTitleDto Title)
            {
                ActivitySource.DeleteTitle(Title.Id);
            }
        }

        private void Edit(Entry entry)
        {

            if (EditingKey is null)
            {
                EditingKey = entry.Key;
                EditingValue = entry.Value;
                return;
            }

            if (entry.Dto is ActivityTitleDto title)
            {
                title.Value = EditingValue;
                ActivitySource.UpdateTitle(title.Id, title);
            }
            else if (entry.Dto is ActivityDescriptionDto description)
            {
                description.Value = EditingValue;
                ActivitySource.UpdateDescription(description.Id, description);
            }

            EditingKey = null;
        }


        private void Favorize(Entry entry)
        {
            if (entry.Dto is ActivityDescriptionDto Description)
            {
                Description.Favorite = !Description.Favorite;
                ActivitySource.UpdateDescription(Description.Id, Description);
            }
            else if (entry.Dto is ActivityTitleDto Title)
            {
                Title.Favorite = !Title.Favorite;
                ActivitySource.UpdateTitle(Title.Id, Title);
            }
        }

        void IDisposable.Dispose()
        {
            Timer?.Dispose();
        }

    }
}