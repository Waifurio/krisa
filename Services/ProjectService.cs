using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BlazorApp1.Models; // Убедитесь, что эта строка присутствует

namespace BlazorApp1.Services
{
    public class ProjectService
    {
        private List<Project> _projects = new List<Project>();
        private int _nextProjectId = 1;

        public ProjectService()
        {
        }

        public Task<List<Project>> GetProjectsAsync()
        {
            return Task.FromResult(_projects);
        }

        public Task<Project> GetProjectByIdAsync(int id)
        {
            return Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));
        }

        public Task AddProjectAsync(Project project)
        {
            project.Id = _nextProjectId++;
            _projects.Add(project);
            return Task.CompletedTask;
        }
    }
}
