using Microsoft.AspNetCore.Mvc;
using MVC_Assignment.Services.Interfaces;
using MVC_Assignment.ViewModels.Member;
using System.Security.Policy;

namespace MVC_Assignment.Controllers
{
    public class MembersController : Controller
    {
        private IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        // List all members
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var memberDetails = await _memberService.GetMemberDetailsAsync(id, ct);
            if (memberDetails is null)
            {
                TempData["ErrorMessage"] = $"Member with ID {id} not found.";
                return RedirectToAction("Index");
            }
            return View(memberDetails);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel CreateMemberViewModel, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(CreateMemberViewModel);
            }

            var result = await _memberService.CreateMemberAsync(CreateMemberViewModel, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Member created successfully.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create member. Email or Phone already exist.";
                return View(CreateMemberViewModel);
            }
        }
    }
}
