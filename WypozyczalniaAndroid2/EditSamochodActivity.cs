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
    [Activity(Label = "EditSamochodActivity")]
    public class EditSamochodActivity : Activity
    {
        EditText editIloscDrzwi;
        EditText editRokProdukcji;
        EditText editMarka;
        EditText editKosztWynajmu;

        int index;
        Samochod samochod;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_editSamochod);

            editIloscDrzwi = FindViewById<EditText>(Resource.Id.editText1);
            editRokProdukcji = FindViewById<EditText>(Resource.Id.editText2);
            editMarka = FindViewById<EditText>(Resource.Id.editText3);
            editKosztWynajmu = FindViewById<EditText>(Resource.Id.editText4);

            index = Intent.GetIntExtra("index", 0);
            samochod = (Samochod)BazaPojazdow.listPojazdow[index];

            editIloscDrzwi.Text = samochod.liczbaDrzwi.ToString();
            editRokProdukcji.Text = samochod.rokProdukcji.ToString();
            editMarka.Text = samochod.marka;
            editKosztWynajmu.Text = samochod.dedykowanyKosztWynajmu.ToString();

            FindViewById<Button>(Resource.Id.button1).Click += SaveChanges;
        }

        private void SaveChanges(object sender, EventArgs e)
        {
            samochod.liczbaDrzwi = int.Parse(editIloscDrzwi.Text);
            samochod.rokProdukcji = ushort.Parse(editRokProdukcji.Text);
            samochod.marka = editMarka.Text;
            samochod.dedykowanyKosztWynajmu = double.Parse(editKosztWynajmu.Text);

            Finish();
        }
    }
}