using Microsoft.AspNetCore.Components;
using TodoList.Model;
using TodoList.Model.SeedWork;
using TodoListBlazorWasm.Components;
using TodoListBlazorWasm.Services;

namespace TodoListBlazorWasm.Pages
{
    public partial class TaskList
    {
        [Inject] private ITaskApiClient TaskApiClient { set; get; }

        protected Confirmation DeleteConfirmation { set; get; }
        protected AssignTask AssignTaskDialog { set; get; }

        private string DeleteId;

        private List<TaskDto> Tasks;

        private TaskListSearch TaskListSearch = new TaskListSearch();
        
        public MetaData MetaData { set; get; } = new MetaData();

        [CascadingParameter]
        public Error Error { set; get;  }
        protected override async Task OnInitializedAsync()
        {
            await GetTasks();
            await base.OnInitializedAsync();
        }

        public async Task SearchTask(TaskListSearch taskListSearch)
        {
            TaskListSearch = taskListSearch;
            await GetTasks();
        }

        public async Task OnDeleteTask(string deleteId)
        {
            DeleteId = deleteId;
            DeleteConfirmation.Show();
        }

        private async Task OnConfirmDeleteTask(bool deleteConfirmed)
        {
            if (deleteConfirmed)
            {
                await TaskApiClient.DeleteTask(DeleteId);
                await GetTasks();
            }
        }

        public void OpenAssignPopup(Guid id)
        {
            AssignTaskDialog.Show(id);
        }

        private async Task AssignTaskSuccess(bool result)
        {
            if (result)
            {
                await GetTasks();
            }
        }

        private async Task GetTasks()
        {
            try
            {
                var pagingResponses = await TaskApiClient.GetTaskList(TaskListSearch);
                Tasks = pagingResponses.Items;
                MetaData = pagingResponses.MetaData;
            }
            catch (Exception ex) 
            {
                Error.LogError(ex);
            }
        }

        public async Task SelectedPage(int pageNumber)
        {
            TaskListSearch.PageNumber = pageNumber;
            await GetTasks();
        }
    }
}
