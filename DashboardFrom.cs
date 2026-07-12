using System;
using System.Windows.Forms;

namespace HostelManagementSystem.Forms
{
    public class DashboardForm : Form
    {
        public DashboardForm()
        {
            Text = "Dashboard";
            Width = 800;
            Height = 450;

            FlowLayoutPanel panel = new FlowLayoutPanel();
            panel.Dock = DockStyle.Fill;

            Button student = new Button();
            student.Text = "Students";
            student.Width = 180;
            student.Height = 60;

            Button room = new Button();
            room.Text = "Rooms";
            room.Width = 180;
            room.Height = 60;

            Button complaint = new Button();
            complaint.Text = "Complaints";
            complaint.Width = 180;
            complaint.Height = 60;

            Button staff = new Button();
            staff.Text = "Staff";
            staff.Width = 180;
            staff.Height = 60;

            Button logout = new Button();
            logout.Text = "Logout";
            logout.Width = 180;
            logout.Height = 60;

            logout.Click += (s, e) =>
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            };

            panel.Controls.Add(student);
            panel.Controls.Add(room);
            panel.Controls.Add(complaint);
            panel.Controls.Add(staff);
            panel.Controls.Add(logout);

            Controls.Add(panel);
        }
    }
}