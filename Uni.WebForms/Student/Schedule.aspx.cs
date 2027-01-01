using System;
using System.Collections.Generic;
using System.Linq;

namespace Uni.WebForms.Student
{
    public partial class SchedulePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadSchedule();
        }

        private void LoadSchedule()
        {
            var res = ApiClient.Get<List<ScheduleItemDto>>("/users/student/schedule");
            if (!res.Success)
            {
                lblError.Text = Server.HtmlEncode(res.Error);
                lblError.Visible = true;
                return;
            }

            var items = res.Data ?? new List<ScheduleItemDto>();
            var slots = items
                .Select(i => new { Key = UiFormat.TimeShort(i.StartTime) + " – " + UiFormat.TimeShort(i.EndTime), Start = UiFormat.TimeShort(i.StartTime) })
                .GroupBy(x => x.Key)
                .Select(g => g.First())
                .OrderBy(x => x.Start)
                .ToList();

            if (slots.Count == 0)
            {
                pnlEmpty.Visible = true;
                pnlGrid.Visible = false;
                return;
            }

            var rows = slots.Select(s =>
            {
                var sunMon = items.FirstOrDefault(i => (UiFormat.TimeShort(i.StartTime) + " – " + UiFormat.TimeShort(i.EndTime)) == s.Key && i.Days == 0);
                var tueWed = items.FirstOrDefault(i => (UiFormat.TimeShort(i.StartTime) + " – " + UiFormat.TimeShort(i.EndTime)) == s.Key && i.Days == 1);
                return new
                {
                    Slot = s.Key,
                    SunHtml = RenderBlock(sunMon, false),
                    MonHtml = RenderBlock(sunMon, false),
                    TueHtml = RenderBlock(tueWed, true),
                    WedHtml = RenderBlock(tueWed, true)
                };
            }).ToList();

            rptSlots.DataSource = rows;
            rptSlots.DataBind();
        }

        private string RenderBlock(ScheduleItemDto item, bool isTueWed)
        {
            if (item == null) return "";
            var cls = isTueWed ? "schedule-block tuewed" : "schedule-block";
            return $"<div class='{cls}'><strong>{Server.HtmlEncode(item.CourseName)}</strong><span style='color:var(--primary);font-size:0.74rem;'>Section {item.SectionNum}</span><span class='text-muted' style='font-size:0.74rem;'>{Server.HtmlEncode(item.InstructorName)}</span></div>";
        }
    }
}
