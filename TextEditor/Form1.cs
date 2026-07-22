using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TextEditor
{
    public partial class Form1 : Form
    {
        private List<int> matchPositions = new List<int>();
        // یک لیستی از اعداد صحیح بساز بساز که شبیه آرایه هست اما اندازش پویا است و قراره موقعیت کلمه های پیدا شده و یا ایندکسش رو درون خودش ذخیره کنه
        private int currentMatchIndex = -1; // کدام نتیجه از لیست ننایج در حال نمایش است؟

        public Form1()
        {
            InitializeComponent();

            

            // اتصال رویدادها
            txtFind.TextChanged += (s, e) => SearchAndCount(); // متن داخل تکست باکس فایند تغییر کند
            btnReplace.Click += (s, e) => ReplaceCurrent(); 
            btnReplaceAll.Click += (s, e) => ReplaceAll();
            btnNext.Click += (s, e) => GoToNextMatch();
            btnPrev.Click += (s, e) => GoToPrevMatch();
        }

        private void SearchAndCount()
        {
            // دو خط زیر نتایج قبلی را پاک میکند
            matchPositions.Clear();
            currentMatchIndex = -1;

            string searchText = txtFind.Text; // متنی که کاربر در جستجو نوشته رو توی یه متغیر جدید ذخیره کن
            if (string.IsNullOrEmpty(searchText)) // اگه کاربر هیچی سرچ نکرده
            {
                lblMatchesFound.Text = "0";
                lblCurrentMatch.Text = "0 / 0";
                return; // از تابع خارج شو
            }

            string content = rtxtMain.Text; // کل متن کاربر رو در متغیری ذخیره کن
            int index = 0; // این متغیر مشخص میکنه که از کجای متن به دنبال کلمه بگردیم
            while (index < content.Length) // تا وقتی که هنوز به انتهای متن نرسیدیم
            {
                int foundIndex = content.IndexOf(searchText, index);
                // در کانتنت، دنبال سرچ تکست بکرد اما جست و جو را از موقعیت ایندکس شروع کن
                // indexOf ? یه تابع امادست که به دنبال یه چیزی میگرده و بهت میگه این چیز از کجا شروع شده از چه ایندکسی
                // اگر چیزی پیدا نکند خودش منفی یک برمیگرداند
                if (foundIndex == -1) break; // اگر چیزی پیدا نکردی از حلقه خارج شو
                matchPositions.Add(foundIndex); // ایندکسی که از سرچ پیدا کردی رو به این متغیر سراسریه اضافه کن
                index = foundIndex + searchText.Length; // ایندکس رو مساوی قرار بده با ایندکسی که پیدا کردی به علاوه طول کلمه جست و جو شده
                // در واقع این کارو کردیم که دوباره همون ایندکس رو پیدا نکنه
            }

            lblMatchesFound.Text = matchPositions.Count.ToString(); // تعداد کلماتی که پیدا شده رو در لیبل نمایش بده

            if (matchPositions.Count > 0) // اگر حداقل یه کلمه پیدا شده باشد
            {
                currentMatchIndex = 0; // انتخاب اولین نتیجه
                HighlightCurrentMatch(); // این تابع رو اجرا کن که اون نتیجه رو هایلایت میکنه و موقعیت فعلی رو نشون میده
            }
            else // اگر هیچ کلمه ای پیدا نشده بود
            {
                lblCurrentMatch.Text = "0 / 0"; // موقعیت فعلی رو صفر نمایش بده
            }
        }

        private void HighlightCurrentMatch()
        {
            // اگر ایندکس فعلی از صفر کوچکتر بود یعنی چیزی پیدا نشده بود، یا بیشتر از تعداد کلمات پیدا شده بود هیچ کاری انجام نده
            if (currentMatchIndex < 0 || currentMatchIndex >= matchPositions.Count)  // بررسی اعتبار 
                return;

            string searchText = txtFind.Text;
            int start = matchPositions[currentMatchIndex];
            int length = searchText.Length; // طول کلمه ای که کاربر جستجو کرده رو ذخیره کن

            rtxtMain.Focus();
            rtxtMain.Select(start, length);
            rtxtMain.ScrollToCaret();
            // درون ریزی رشته
            lblCurrentMatch.Text = $"{currentMatchIndex + 1} / {matchPositions.Count}"; // لیبل نتیجه فعلی رو به روز کن
        }

        private void GoToNextMatch()
        {
            if (matchPositions.Count == 0) return; // اگه هیچی پیدا نشده بود هیچ کاری نکن
            currentMatchIndex = (currentMatchIndex + 1) % matchPositions.Count;
            HighlightCurrentMatch();
        }

        private void GoToPrevMatch()
        {
            if (matchPositions.Count == 0) return; // اگه هیچی پیدا نشده بود هیچ کاری نکن
            currentMatchIndex--; // یدونه از نتیجه فعلی کم کن
            if (currentMatchIndex < 0) // اگه بعد کم کردن از صفر کمتر شد دوباره برگرد به اخری
                currentMatchIndex = matchPositions.Count - 1; // برای این منهای یک شد چون اندیس از صفر شروع میشه تا ان منهای یک
            HighlightCurrentMatch();
        }

        private void ReplaceCurrent()
        {
            if (matchPositions.Count == 0) return; // بدیهی
            if (currentMatchIndex < 0 || currentMatchIndex >= matchPositions.Count) return; // بررسی اعتبار

            string searchText = txtFind.Text;
            string replaceText = txtReplace.Text;
            int start = matchPositions[currentMatchIndex];
            int length = searchText.Length;

            rtxtMain.Text = rtxtMain.Text.Remove(start, length);
            rtxtMain.Text = rtxtMain.Text.Insert(start, replaceText);

            // دوباره جستجو کن تا تعداد به روز بشه
            SearchAndCount();
        }

        private void ReplaceAll()
        {
            if (matchPositions.Count == 0) return; // بدیهی

            string searchText = txtFind.Text;
            string replaceText = txtReplace.Text;
            rtxtMain.Text = rtxtMain.Text.Replace(searchText, replaceText);

            SearchAndCount(); // دوباره جستجو کن
        }
    }
}
