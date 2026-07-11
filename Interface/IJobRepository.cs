using GarageManagementSystem.Models;

namespace GarageManagementSystem.Interfaces
{
    public interface IJobRepository
    {
        List<Job> GetAllJobs();

        Job GetJobById(int id);

        Job AddJob(Job job);

        Job UpdateJob(Job job);

        Job DeleteJob(int id);
    }
}