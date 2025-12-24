using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using baitaptuan8.Models;

namespace baitaptuan8
{
    public partial class Form1 : Form
    {
        private SchoolContext context;
        private BindingSource bindingSource;
        private int currentIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            context = new SchoolContext();
            bindingSource = new BindingSource();
            
            // Khởi tạo ComboBox với các ngành học
            cmbMajor.Items.AddRange(new string[] { "Công nghệ thông tin", "Kế toán", "Quản trị kinh doanh", "Ngôn ngữ Anh", "Toán học" });
            
            LoadData();
        }

        private void LoadData()
        {
            var students = context.Students.ToList();
            bindingSource.DataSource = students;
            dataGridView1.DataSource = bindingSource;
            
            if (students.Count > 0)
            {
                currentIndex = 0;
                DisplayCurrentStudent();
            }
        }

        private bool isUpdating = false;

        private void DisplayCurrentStudent()
        {
            if (bindingSource.Count > 0 && currentIndex >= 0 && currentIndex < bindingSource.Count && !isUpdating)
            {
                isUpdating = true;
                var student = (Student)bindingSource[currentIndex];
                txtFullName.Text = student.FullName;
                txtAge.Text = student.Age?.ToString() ?? "";
                cmbMajor.Text = student.Major;
                
                dataGridView1.ClearSelection();
                dataGridView1.Rows[currentIndex].Selected = true;
                isUpdating = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên!");
                return;
            }

            var student = new Student
            {
                FullName = txtFullName.Text.Trim(),
                Age = int.TryParse(txtAge.Text, out int age) ? age : (int?)null,
                Major = cmbMajor.Text
            };

            context.Students.Add(student);
            context.SaveChanges();
            
            LoadData();
            ClearInputs();
            MessageBox.Show("Thêm sinh viên thành công!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                var student = (Student)bindingSource.Current;
                context.Students.Remove(student);
                context.SaveChanges();
                
                LoadData();
                ClearInputs();
                MessageBox.Show("Xóa sinh viên thành công!");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên!");
                return;
            }

            var student = (Student)bindingSource.Current;
            student.FullName = txtFullName.Text.Trim();
            student.Age = int.TryParse(txtAge.Text, out int age) ? age : (int?)null;
            student.Major = cmbMajor.Text;

            context.SaveChanges();
            
            LoadData();
            MessageBox.Show("Cập nhật sinh viên thành công!");
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < bindingSource.Count - 1)
            {
                currentIndex++;
                DisplayCurrentStudent();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                DisplayCurrentStudent();
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 && !isUpdating)
            {
                currentIndex = dataGridView1.SelectedRows[0].Index;
                var student = (Student)bindingSource[currentIndex];
                txtFullName.Text = student.FullName;
                txtAge.Text = student.Age?.ToString() ?? "";
                cmbMajor.Text = student.Major;
            }
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtAge.Clear();
            cmbMajor.SelectedIndex = -1;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            context?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
