using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp9
{
    public partial class Form1 : Form
    {

        private readonly Color HeaderTopColor = Color.FromArgb(30, 125, 225);
        private readonly Color HeaderBottomColor = Color.FromArgb(12, 80, 175);
        private readonly Color CardBodyColor = Color.FromArgb(245, 249, 255);
        private readonly Color CardBorderColor = Color.FromArgb(120, 175, 225);


        public Form1()
        {
            InitializeComponent();
        }
        // 5 METHODS ==>DRY => DON`T REPEATE YOUR SELF
        // 1. دالة عامة لرسم أي كارت بحواف دائرية وهيدر علوي اختياري
        private void DrawCardBox(Panel panel, PaintEventArgs e, int headerHeight = 28, int radius = 12)
        {
            if (panel == null || panel.Width <= 2 || panel.Height <= 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0) return;

            using (GraphicsPath path = CreateRoundedRectanglePath(rect, d))
            {
                panel.Region = new Region(path);

                using (var bodyBrush = new SolidBrush(CardBodyColor))
                {
                    g.FillPath(bodyBrush, path);
                }

                if (headerHeight > 0 && headerHeight < rect.Height)
                {
                    Rectangle headerRect = new Rectangle(0, 0, rect.Width, headerHeight);
                    using (var headerBrush = new LinearGradientBrush(
                        headerRect,
                        HeaderTopColor,
                        HeaderBottomColor,
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(headerBrush, headerRect);
                    }
                }

                using (Pen borderPen = new Pen(CardBorderColor, 1.2f))
                {
                    g.DrawPath(borderPen, path);
                }
            }
        }


        // دالة مساعدة داخلية لتكوين مسار المستطيل ذي الحواف الدائرية مرة واحدة
        private GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int diameter)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }


        // 2. دالة مخصوصة لشريط مسطح بحواف دائرية بدون هيدر أزرق (مثلاً شريط المسار أو الحالة)
        private void DrawFlatRoundedBar(Panel panel, PaintEventArgs e, Color bgColor, int radius = 10)
        {
            if (panel == null || panel.Width <= 2 || panel.Height <= 2) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            int d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            if (d <= 0) return;

            using (GraphicsPath path = CreateRoundedRectanglePath(rect, d))
            {
                panel.Region = new Region(path);

                using (var brush = new SolidBrush(bgColor))
                {
                    g.FillPath(brush, path);
                }

                using (Pen borderPen = new Pen(CardBorderColor, 1f))
                {
                    g.DrawPath(borderPen, path);
                }
            }
        }

        // 3. دالة عامة لتظليل العنصر المتحدد في ListView بلون أزرق ناعم موحد
        private void DrawSelectedItemHighlight(ListView lv, DrawListViewItemEventArgs e)
        {
            if (lv == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isSelected = e.Item.Selected;

            if (isSelected)
            {
                Rectangle selRect = new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 1, e.Bounds.Width - 4, e.Bounds.Height - 2);
                using (var fillBrush = new SolidBrush(Color.FromArgb(195, 225, 252)))
                using (var borderPen = new Pen(Color.FromArgb(110, 175, 235), 1f))
                {
                    g.FillRectangle(fillBrush, selRect);
                    g.DrawRectangle(borderPen, selRect);
                }
            }
            else
            {
                using (var bgBrush = new SolidBrush(lv.BackColor))
                {
                    g.FillRectangle(bgBrush, e.Bounds);
                }
            }

            int textX = e.Bounds.X + 8;
            if (lv.SmallImageList != null && e.Item.ImageIndex >= 0 && e.Item.ImageIndex < lv.SmallImageList.Images.Count)
            {
                Image img = lv.SmallImageList.Images[e.Item.ImageIndex];
                int imgY = e.Bounds.Y + (e.Bounds.Height - img.Height) / 2;
                g.DrawImage(img, e.Bounds.X + 6, imgY, img.Width, img.Height);
                textX = e.Bounds.X + 6 + img.Width + 8;
            }

            Color textColor = isSelected ? Color.FromArgb(15, 45, 85) : lv.ForeColor;
            int textY = e.Bounds.Y + (e.Bounds.Height - e.Item.Font.Height) / 2;
            using (var textBrush = new SolidBrush(textColor))
            {
                g.DrawString(e.Item.Text, e.Item.Font, textBrush, textX, textY);
            }
        }
            /////////////////////////////////////////////////////////////////////////////////////////
            /// function file and directory details
            // 1. دالة بتضيف صف واحد جاهز بالبيانات والأيقونة المناسبة
            private void AddExplorerRow(string name, string type, string size, string modifiedDate, int imageIndex, string fullPath = "")
            {
            ListViewItem item = new ListViewItem(name);
            item.ImageIndex = imageIndex;
            item.Tag = fullPath; // بنخزن المسار الكامل هنا عشان نحتاجه في File Details أو الفتح

            // إضافة باقي الأعمدة بالترتيب (Type, Size, Modified Date)
            item.SubItems.Add(type);
            item.SubItems.Add(size);
            item.SubItems.Add(modifiedDate);

            lst_files.Items.Add(item);
            }
        


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstquickaccess_Paint(object sender, PaintEventArgs e)
        {
           
          
        }
        
        
        

        private void tableLayoutPanel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstquickaccess_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
           
            DrawSelectedItemHighlight(lstquickaccess, e);
        }

        private void pnlquickaccess_Paint(object sender, PaintEventArgs e)
        {
            DrawCardBox(pnlquickaccess, e, headerHeight: 30, radius: 12);
        }

        private void lst_files_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {

            // العمود الأول (0) بيترسم في DrawItem مع الأيقونة والتظليل
            if (e.ColumnIndex == 0) return;

            bool isSelected = e.Item.Selected;

            // رسم خلفية الخلية حسب حالة التحديد
            if (isSelected)
            {
                Rectangle subRect = new Rectangle(e.Bounds.X, e.Bounds.Y + 1, e.Bounds.Width, e.Bounds.Height - 2);
                using (var fillBrush = new SolidBrush(Color.FromArgb(195, 225, 252)))
                {
                    e.Graphics.FillRectangle(fillBrush, subRect);
                }
            }
            else
            {
                using (var bgBrush = new SolidBrush(lst_files.BackColor))
                {
                    e.Graphics.FillRectangle(bgBrush, e.Bounds);
                }
            }

            // رسم نص الـ SubItem في منتصف الخلية رأسياً
            Color textColor = isSelected ? Color.FromArgb(15, 45, 85) : lst_files.ForeColor;
            int textY = e.Bounds.Y + (e.Bounds.Height - e.Item.Font.Height) / 2;
            Rectangle textRect = new Rectangle(e.Bounds.X + 6, textY, e.Bounds.Width - 10, e.Item.Font.Height + 2);

            TextRenderer.DrawText(
                e.Graphics,
                e.SubItem.Text,
                e.Item.Font,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
            );
        }
       

        private void lst_files_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            DrawSelectedItemHighlight(lst_files, e);
        }

        private void lst_files_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           //للتحربه فقط
            lst_files.Items.Clear();
            AddExplorerRow("Projects", "File Folder", "-", "11/02/2026 08:15 PM", 0);
            AddExplorerRow("Notes.txt", "Text Document", "2 KB", "11/02/2026 08:25 PM", 1);
            AddExplorerRow("Photo.png", "PNG File", "245 KB", "11/02/2026 08:30 PM", 2);
        }

        private void tableLayoutPanel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lbl_create_val_Click(object sender, EventArgs e)
        {

        }
    }
    
}
