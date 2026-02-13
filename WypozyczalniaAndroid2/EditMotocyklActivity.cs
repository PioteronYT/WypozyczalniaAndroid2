using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WypozyczalniaAndroid2.Model;

namespace WypozyczalniaAndroid2
{
    [Activity(Label = "EditMotocyklActivity")]
    public class EditMotocyklActivity : Activity
    {
        CheckBox checkCzyZabytokowy;
        EditText editRokProdukcji;
        EditText editMarka;

        int index;
        Motocykl motocykl;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_editMotocykl);

            checkCzyZabytokowy = FindViewById<CheckBox>(Resource.Id.checkBox1);
            editRokProdukcji = FindViewById<EditText>(Resource.Id.editText1);
            editMarka = FindViewById<EditText>(Resource.Id.editText2);

            index = Intent.GetIntExtra("index", 0);
            motocykl = (Motocykl)BazaPojazdow.listPojazdow[index];

            checkCzyZabytokowy.Checked = motocykl.czyZabytkowy;
            editRokProdukcji.Text = motocykl.rokProdukcji.ToString();
            editMarka.Text = motocykl.marka;

            FindViewById<Button>(Resource.Id.button1).Click += SaveChanges;
        }

        private void SaveChanges(object sender, EventArgs e)
        {
            motocykl.czyZabytkowy = checkCzyZabytokowy.Checked;
            motocykl.rokProdukcji = ushort.Parse(editRokProdukcji.Text);
            motocykl.marka = editMarka.Text;

            Finish();
        }
    }
}