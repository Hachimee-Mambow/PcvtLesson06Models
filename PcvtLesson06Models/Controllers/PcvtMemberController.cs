using Microsoft.AspNetCore.Mvc;
using PcvtLesson06Models.Models;

namespace PcvtLesson06Models.Controllers
{
    public class PcvtMemberController : Controller
    {
        //mock data
        private static readonly List<PcvtMember> _pcvtMembers = new List<PcvtMember>()
        {
            new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "VinhTan",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "phitan1062@gmail.com",
        PcvtMemberFullName = "Phí Công Vĩnh Tấn"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user02",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user02@gmail.com",
        PcvtMemberFullName = "Trần Thị Bình"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user03",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user03@gmail.com",
        PcvtMemberFullName = "Lê Văn Cường"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user04",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user04@gmail.com",
        PcvtMemberFullName = "Phạm Thị Dung"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user05",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user05@gmail.com",
        PcvtMemberFullName = "Hoàng Văn Em"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user06",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user06@gmail.com",
        PcvtMemberFullName = "Vũ Thị Hoa"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user07",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user07@gmail.com",
        PcvtMemberFullName = "Đặng Văn Khánh"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user08",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user08@gmail.com",
        PcvtMemberFullName = "Bùi Thị Lan"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user09",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user09@gmail.com",
        PcvtMemberFullName = "Đỗ Văn Minh"
    },
    new PcvtMember
    {
        PcvtMemberId = Guid.NewGuid().ToString(),
        PcvtMemberUserName = "user10",
        PcvtMemberPassword = "123456",
        PcvtMemberEmail = "user10@gmail.com",
        PcvtMemberFullName = "Nguyễn Thị Ngọc"
    }
        };
        //GET: LIST
        public IActionResult PcvtIndex()
        {
            return View(_pcvtMembers);
        }
        //Creat
        public IActionResult PcvtCreate()
        {
            return View();
        }
        //Creat submit fors
        [HttpPost]
        public IActionResult PcvtCreate(PcvtMember pcvtMember)
        {
            pcvtMember.PcvtMemberId = Guid.NewGuid().ToString();
            _pcvtMembers.Add(pcvtMember);
            return RedirectToAction("PcvtIndex");
        }

        //pcvtEdit
        public IActionResult PcvtEdit(string id)
        {
            var pcvtMember= _pcvtMembers.FirstOrDefault(x=>x.PcvtMemberId.Equals(id));
            return View(pcvtMember);
        }

        //Edit submit fors
        [HttpPost]
        public IActionResult PcvtEdit(string id, PcvtMember pcvtMember)
        {
            for (int i =0;i < _pcvtMembers.Count; i++ )
            {
                if(_pcvtMembers[i].PcvtMemberId == id)
                {
                    _pcvtMembers[i].PcvtMemberId=pcvtMember.PcvtMemberId;
                    _pcvtMembers[i].PcvtMemberUserName = pcvtMember.PcvtMemberUserName;
                    _pcvtMembers[i].PcvtMemberPassword = pcvtMember.PcvtMemberPassword;
                    _pcvtMembers[i].PcvtMemberFullName = pcvtMember.PcvtMemberFullName;
                    _pcvtMembers[i].PcvtMemberEmail = pcvtMember.PcvtMemberEmail;

                    break;
                }
                
            }    

            return RedirectToAction("PcvtIndex");
        }
        //Detail
        public IActionResult PcvtDetails(string id)
        {
            var pcvtMember = _pcvtMembers.FirstOrDefault(x => x.PcvtMemberId.Equals(id)); 
            return View(pcvtMember);
        }
        //Get Delete
        public IActionResult PcvtDelete(string id)
        {
            var pcvtMember = _pcvtMembers.FirstOrDefault(x => x.PcvtMemberId.Equals(id));
            return View(pcvtMember);
        }
        //Post PcvtDelete
        [HttpPost, ActionName("PcvtDelete")]
        [ValidateAntiForgeryToken]
        public IActionResult PcvtDeleteConfirmed(string id)
        {
            var pcvtMember = _pcvtMembers.FirstOrDefault(x => x.PcvtMemberId.Equals(id));
            if (pcvtMember != null)
            {
                _pcvtMembers.Remove(pcvtMember);
            }    
            return View(pcvtMember);
        }
        public IActionResult PcvtGetDetails()
        {
            var PcvtMember = new PcvtMember()
            {
                PcvtMemberId = Guid.NewGuid().ToString(),
                PcvtMemberUserName = "VinhTan",
                PcvtMemberPassword = "Tan1062",
                PcvtMemberFullName = "Phí Công Vĩnh Tấn",
                PcvtMemberEmail = "phitan1062@gmail.com"
            };
            return View(PcvtMember);
        }
    }
}
