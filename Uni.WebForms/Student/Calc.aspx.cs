using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace Uni.WebForms.Student
{
    public partial class CalcPage : System.Web.UI.Page
    {
        private Dictionary<string, string> ExpectedGrades
        {
            get => ViewState["ExpectedGrades"] as Dictionary<string, string> ?? new Dictionary<string, string>();
            set => ViewState["ExpectedGrades"] = value;
        }

        private List<CalcTempCourse> TempCourses
        {
            get => ViewState["TempCourses"] as List<CalcTempCourse> ?? new List<CalcTempCourse>();
            set => ViewState["TempCourses"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                BindCalculator();
        }

        private void CaptureExpectedInputs()
        {
            var map = ExpectedGrades;
            foreach (RepeaterItem item in rptReal.Items)
            {
                var isExp = (HiddenField)item.FindControl("hfIsExpected");
                var key = (HiddenField)item.FindControl("hfKey");
                var txt = (TextBox)item.FindControl("txtExpected");
                if (isExp != null && isExp.Value == "True" && key != null && txt != null)
                    map[key.Value] = txt.Text.Trim();
            }
            ExpectedGrades = map;
        }

        private void BindCalculator()
        {
            var res = ApiClient.Get<StudentGradesSummaryDto>("/users/student/grades");
            if (!res.Success)
            {
                lblError.Text = Server.HtmlEncode(res.Error);
                lblError.Visible = true;
                return;
            }

            var real = res.Data.Courses ?? new List<StudentGradeRowDto>();
            var temps = TempCourses;
            var expected = ExpectedGrades;

            rptReal.DataSource = real;
            rptReal.DataBind();
            rptTemp.DataSource = temps;
            rptTemp.DataBind();

            var grades = new List<decimal>();
            int completed = 0, enrolled = 0, dropped = 0;

            for (int i = 0; i < real.Count; i++)
            {
                var c = real[i];
                if (c.State == 1) completed++;
                else if (c.State == 0) enrolled++;
                else if (c.State == 2) { dropped++; continue; }

                decimal parsed;
                var key = c.CourseName + "__" + i;
                if (expected.ContainsKey(key) && decimal.TryParse(expected[key], out parsed) && parsed >= 0 && parsed <= 100)
                    grades.Add(parsed);
                else if (c.Grade.HasValue)
                    grades.Add(c.Grade.Value);
            }

            foreach (var t in temps)
                grades.Add(t.Grade);

            var actualAvg = res.Data.Average;
            decimal? projectedAvg = grades.Count > 0 ? grades.Average() : (decimal?)null;

            litActual.Text = actualAvg.HasValue ? $"{actualAvg.Value:0.00}%" : "—";
            litProjected.Text = projectedAvg.HasValue ? $"{projectedAvg.Value:0.00}%" : "—";
            litProjectedSmall.Text = litProjected.Text;
            barActual.Style["width"] = $"{Math.Min(100, actualAvg ?? 0):0.##}%";
            barProj.Style["width"] = $"{Math.Min(100, projectedAvg ?? 0):0.##}%";

            if (actualAvg.HasValue && projectedAvg.HasValue)
            {
                var diff = projectedAvg.Value - actualAvg.Value;
                lblDelta.Text = diff >= 0 ? $"▲ +{diff:0.00}% vs actual" : $"▼ {diff:0.00}% vs actual";
                lblDelta.Visible = true;
            }
            else
            {
                lblDelta.Visible = false;
            }

            litCompleted.Text = completed.ToString();
            litEnrolled.Text = enrolled.ToString();
            litDropped.Text = dropped.ToString();
            litTemp.Text = temps.Count.ToString();

            decimal targetVal;
            if (decimal.TryParse(txtTarget.Text, out targetVal) && targetVal >= 0 && targetVal <= 100 && grades.Count > 0)
            {
                var needed = targetVal * (grades.Count + 1) - grades.Sum();
                if (needed > 100) litGoalResult.Text = $"Over 100% needed ({needed:0.00}%)";
                else if (needed <= 0) litGoalResult.Text = "Goal already reached";
                else litGoalResult.Text = $"Need {needed:0.00}% in 1 more course";
            }
            else
            {
                litGoalResult.Text = "—";
            }
        }

        protected string GetRowGradeText(int index, object courseName, object grade)
        {
            if (grade != null) return string.Format("{0:0.00}", grade);
            var key = courseName + "__" + index;
            return ExpectedGrades.ContainsKey(key) ? ExpectedGrades[key] : "";
        }

        protected void btnAddTemp_Click(object sender, EventArgs e)
        {
            CaptureExpectedInputs();
            decimal grade;
            if (string.IsNullOrWhiteSpace(txtTempName.Text) || !decimal.TryParse(txtTempGrade.Text, out grade) || grade < 0 || grade > 100)
                return;

            var list = TempCourses;
            list.Add(new CalcTempCourse { Id = Guid.NewGuid().ToString("N"), Name = txtTempName.Text.Trim(), Grade = grade });
            TempCourses = list;
            txtTempName.Text = "";
            txtTempGrade.Text = "";
            BindCalculator();
        }

        protected void rptTemp_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "Remove") return;
            CaptureExpectedInputs();
            var id = e.CommandArgument.ToString();
            TempCourses = TempCourses.Where(t => t.Id != id).ToList();
            BindCalculator();
        }

        protected void Recalc_Click(object sender, EventArgs e)
        {
            CaptureExpectedInputs();
            BindCalculator();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ExpectedGrades = new Dictionary<string, string>();
            TempCourses = new List<CalcTempCourse>();
            BindCalculator();
        }
    }
}
