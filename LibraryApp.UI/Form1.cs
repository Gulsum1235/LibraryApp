using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Business;
using LibraryApp.Entities;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        private readonly AuthorManager _authorManager = new AuthorManager();
        private readonly BookManager _bookManager = new BookManager();
        private readonly MemberManager _memberManager = new MemberManager();
        private readonly LoanManager _loanManager = new LoanManager();

        private DataGridView dgvAuthors, dgvBooks, dgvMembers, dgvLoans;
        private TextBox txtAuthorName, txtAuthorCountry;
        private TextBox txtBookTitle, txtBookAuthorId, txtBookYear;
        private TextBox txtMemberName, txtMemberEmail, txtMemberPhone;
        private TextBox txtLoanBookId, txtLoanMemberId;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            LoadAllData();
        }

        private void SetupUI()
        {
            this.Text = "Kitabxana İdarəetmə Sistemi (LibraryApp)";
            this.Size = new Size(900, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            TabControl tabs = new TabControl { Dock = DockStyle.Fill };

           
            TabPage tabAuthors = new TabPage("Müəlliflər");
            dgvAuthors = new DataGridView { Location = new Point(10, 10), Size = new Size(850, 320), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            Label l1 = new Label { Text = "Ad Soyad:", Location = new Point(10, 350), AutoSize = true };
            txtAuthorName = new TextBox { Location = new Point(80, 347), Width = 200 };
            Label l2 = new Label { Text = "Ölkə:", Location = new Point(300, 350), AutoSize = true };
            txtAuthorCountry = new TextBox { Location = new Point(350, 347), Width = 150 };
            Button btnAddAuthor = new Button { Text = "Əlavə et", Location = new Point(520, 345), Width = 100 };
            btnAddAuthor.Click += (s, e) => TryExecute(() => {
                _authorManager.Add(new Author { FullName = txtAuthorName.Text, Country = txtAuthorCountry.Text });
                txtAuthorName.Clear(); txtAuthorCountry.Clear();
                LoadAuthors();
            });
            Button btnDelAuthor = new Button { Text = "Seçiləni Sil", Location = new Point(630, 345), Width = 100 };
            btnDelAuthor.Click += (s, e) => TryExecute(() => {
                if (dgvAuthors.CurrentRow == null) return;
                int id = (int)dgvAuthors.CurrentRow.Cells["AuthorId"].Value;
                _authorManager.Delete(id);
                LoadAuthors();
            });
            tabAuthors.Controls.AddRange(new Control[] { dgvAuthors, l1, txtAuthorName, l2, txtAuthorCountry, btnAddAuthor, btnDelAuthor });

            
            TabPage tabBooks = new TabPage("Kitablar");
            dgvBooks = new DataGridView { Location = new Point(10, 10), Size = new Size(850, 320), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            Label lb1 = new Label { Text = "Kitabın adı:", Location = new Point(10, 350), AutoSize = true };
            txtBookTitle = new TextBox { Location = new Point(90, 347), Width = 200 };
            Label lb2 = new Label { Text = "Müəllif ID:", Location = new Point(305, 350), AutoSize = true };
            txtBookAuthorId = new TextBox { Location = new Point(375, 347), Width = 60 };
            Label lb3 = new Label { Text = "İl:", Location = new Point(450, 350), AutoSize = true };
            txtBookYear = new TextBox { Location = new Point(475, 347), Width = 70 };
            Button btnAddBook = new Button { Text = "Əlavə et", Location = new Point(560, 345), Width = 100 };
            btnAddBook.Click += (s, e) => TryExecute(() => {
                _bookManager.Add(new Book
                {
                    Title = txtBookTitle.Text,
                    AuthorId = int.Parse(txtBookAuthorId.Text),
                    PublishYear = int.Parse(txtBookYear.Text),
                    IsAvailable = true
                });
                txtBookTitle.Clear(); txtBookAuthorId.Clear(); txtBookYear.Clear();
                LoadBooks();
            });
            Button btnDelBook = new Button { Text = "Seçiləni Sil", Location = new Point(670, 345), Width = 100 };
            btnDelBook.Click += (s, e) => TryExecute(() => {
                if (dgvBooks.CurrentRow == null) return;
                int id = (int)dgvBooks.CurrentRow.Cells["BookId"].Value;
                _bookManager.Delete(id);
                LoadBooks();
            });
            tabBooks.Controls.AddRange(new Control[] { dgvBooks, lb1, txtBookTitle, lb2, txtBookAuthorId, lb3, txtBookYear, btnAddBook, btnDelBook });

            
            TabPage tabMembers = new TabPage("Üzvlər");
            dgvMembers = new DataGridView { Location = new Point(10, 10), Size = new Size(850, 320), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            Label lm1 = new Label { Text = "Ad Soyad:", Location = new Point(10, 350), AutoSize = true };
            txtMemberName = new TextBox { Location = new Point(80, 347), Width = 160 };
            Label lm2 = new Label { Text = "Email:", Location = new Point(250, 350), AutoSize = true };
            txtMemberEmail = new TextBox { Location = new Point(295, 347), Width = 160 };
            Label lm3 = new Label { Text = "Tel:", Location = new Point(465, 350), AutoSize = true };
            txtMemberPhone = new TextBox { Location = new Point(495, 347), Width = 110 };
            Button btnAddMember = new Button { Text = "Əlavə et", Location = new Point(615, 345), Width = 90 };
            btnAddMember.Click += (s, e) => TryExecute(() => {
                _memberManager.Add(new Member { FullName = txtMemberName.Text, Email = txtMemberEmail.Text, Phone = txtMemberPhone.Text });
                txtMemberName.Clear(); txtMemberEmail.Clear(); txtMemberPhone.Clear();
                LoadMembers();
            });
            Button btnDelMember = new Button { Text = "Seçiləni Sil", Location = new Point(715, 345), Width = 100 };
            btnDelMember.Click += (s, e) => TryExecute(() => {
                if (dgvMembers.CurrentRow == null) return;
                int id = (int)dgvMembers.CurrentRow.Cells["MemberId"].Value;
                _memberManager.Delete(id);
                LoadMembers();
            });
            tabMembers.Controls.AddRange(new Control[] { dgvMembers, lm1, txtMemberName, lm2, txtMemberEmail, lm3, txtMemberPhone, btnAddMember, btnDelMember });

            
            TabPage tabLoans = new TabPage("İcarələr");
            dgvLoans = new DataGridView { Location = new Point(10, 10), Size = new Size(850, 320), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true };
            Label ll1 = new Label { Text = "Kitab ID:", Location = new Point(10, 350), AutoSize = true };
            txtLoanBookId = new TextBox { Location = new Point(75, 347), Width = 80 };
            Label ll2 = new Label { Text = "Üzv ID:", Location = new Point(175, 350), AutoSize = true };
            txtLoanMemberId = new TextBox { Location = new Point(230, 347), Width = 80 };
            Button btnAddLoan = new Button { Text = "Kitab Ver", Location = new Point(330, 345), Width = 100 };
            btnAddLoan.Click += (s, e) => TryExecute(() => {
                _loanManager.Add(new Loan
                {
                    BookId = int.Parse(txtLoanBookId.Text),
                    MemberId = int.Parse(txtLoanMemberId.Text),
                    LoanDate = DateTime.Now
                });
                txtLoanBookId.Clear(); txtLoanMemberId.Clear();
                LoadLoans();
                LoadBooks();
            });
            Button btnReturnLoan = new Button { Text = "Kitabı Qaytar", Location = new Point(445, 345), Width = 110 };
            btnReturnLoan.Click += (s, e) => TryExecute(() => {
                if (dgvLoans.CurrentRow == null) return;
                int id = (int)dgvLoans.CurrentRow.Cells["LoanId"].Value;
                _loanManager.ReturnBook(id);
                LoadLoans();
                LoadBooks();
            });
            tabLoans.Controls.AddRange(new Control[] { dgvLoans, ll1, txtLoanBookId, ll2, txtLoanMemberId, btnAddLoan, btnReturnLoan });

            tabs.TabPages.AddRange(new TabPage[] { tabAuthors, tabBooks, tabMembers, tabLoans });
            this.Controls.Add(tabs);
        }

        private void LoadAllData()
        {
            TryExecute(() => {
                LoadAuthors();
                LoadBooks();
                LoadMembers();
                LoadLoans();
            });
        }

        private void LoadAuthors() => dgvAuthors.DataSource = _authorManager.GetAll();
        private void LoadBooks() => dgvBooks.DataSource = _bookManager.GetAll();
        private void LoadMembers() => dgvMembers.DataSource = _memberManager.GetAll();
        private void LoadLoans() => dgvLoans.DataSource = _loanManager.GetAll();

        private void TryExecute(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
