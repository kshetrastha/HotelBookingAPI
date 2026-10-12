using Application.Controllers.Common;
using Application.Interface.SuperAdmin.Settings;
using Application.Models.SuperAdmin.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Application.Areas.SuperAdmin.Controllers.Settings
{
    [Area("SuperAdmin")]
    public class JobScheduleController : BaseController
    {
        private readonly IJobScheduleService _jobScheduleService;

        public JobScheduleController(IJobScheduleService jobScheduleService)
        {
            _jobScheduleService = jobScheduleService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _jobScheduleService.GetAll();
            return View(data);
        }

        public IActionResult Create()
        {
            return View(new CreateJobScheduleDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(JobScheduleDto model)
        {
            var data = await _jobScheduleService.Create(model);
            return Json(data);
        }

        public async Task<IActionResult> Update(Guid Id)
        {
            var data = await _jobScheduleService.GetById(Id);
            if (data == null) return NotFound();

            var model = new UpdateJobScheduleDto
            {
                Id = data.Id,
                JobName = data.JobName,
                JobKey = data.JobKey,
                CronExpression = data.CronExpression,
                Description = data.Description,
                IsActive = data.IsActive
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateJobScheduleDto model)
        {
            var data = await _jobScheduleService.Update(model);
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var data = await _jobScheduleService.Delete(Id);
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> Trigger(string Id)
        {
            var data = await _jobScheduleService.Trigger(Id);
            return Json(data);
        }
    }
}
