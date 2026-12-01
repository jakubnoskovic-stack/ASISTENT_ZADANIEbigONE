namespace skuskaBigOne;


class filmoteka
{
   public List<film> Zoznam_Filmov = new List<film>();


   public void Pridaj_Filmy()
   {
       film Inception = new film();
       Inception.Nazov_Filmu = "Inception";
       Inception.Minutaz_filmu = 148;
       Inception.Pozrety = true;
       Zoznam_Filmov.Add(Inception);
      
       film Interstellar = new film();
       Interstellar.Nazov_Filmu = "Interstellar";
       Interstellar.Minutaz_filmu = 169;
       Interstellar.Pozrety = false;
       Zoznam_Filmov.Add(Interstellar);
      
       film Avatar = new film();
       Avatar.Nazov_Filmu = "Avatar";
       Avatar.Minutaz_filmu = 162;
       Avatar.Pozrety = false;
       Zoznam_Filmov.Add(Avatar);
   }


   public void Vypis_Filmy()
   {
       for (int i = 0; i <= Zoznam_Filmov.Count; i++)
       {
           Zoznam_Filmov[i].Vypis_Film();
       }
   }
  
   public void vypis_Nepozrete_Filmy()
   {
       for (int i = 0; i <= Zoznam_Filmov.Count; i++)
       {
           if (!Zoznam_Filmov[i].Pozrety)
           {
               Zoznam_Filmov[i].Vypis_Film();
           }
       }
   }


   public void Vypis_Zvysnu_Minutaz()
   {
       int zvysna_Minutaz=0;
       for (int i = 0; i <= Zoznam_Filmov.Count; i++)
       {
           zvysna_Minutaz = zvysna_Minutaz + Zoznam_Filmov[i].Minutaz_filmu;
       }
       Console.WriteLine($"Zostava Pozrieť: {zvysna_Minutaz} min");
   }


   public void oznac_Film()
   {
       Console.Write("Aký film chceš označiť?: ");
       string Oznacený_film = Console.ReadLine();
       for (int i = 0; i < Zoznam_Filmov.Count; i++)
       {
           if (Zoznam_Filmov[i].Nazov_Filmu.Contains(Oznacený_film))
           {
               Zoznam_Filmov[i].Pozrety = true;
           }
           else
           {
               Console.WriteLine("Film Matrix sa vo filmotéke nenachádza.");
           }
       }
   }
}


class film
{
   public string Nazov_Filmu;
   public int Minutaz_filmu;
   public bool Pozrety=false;


   public void Vypis_Film()
   {
       if (Pozrety)
       {
           Console.WriteLine($"Názov: {Nazov_Filmu}, Dĺžka: {Minutaz_filmu} min, Pozretý");
       }
       else
       {
           Console.WriteLine($"Názov: {Nazov_Filmu}, Dĺžka: {Minutaz_filmu} min, Nepozretý");
       }
   }
}




class Program
{
   static void Main(string[] args)
   {
       filmoteka Kino = new filmoteka();
      
       Kino.Pridaj_Filmy();


       Console.WriteLine("Príkazy: All, ToWatch, Time, Mark, Exit");
       while (true)
       {
           Console.Write("Zadaj príkaz: ");
           string prikaz = Console.ReadLine();


           if (prikaz == "All")
           {
               Kino.Vypis_Filmy();
           }
           else if (prikaz == "ToWatch")
           {
               Kino.vypis_Nepozrete_Filmy();
           }
           else if (prikaz == "Time")
           {
               Kino.Vypis_Zvysnu_Minutaz();
           }
           else if (prikaz == "Mark")
           {
               Kino.oznac_Film();
           }
           else if (prikaz == "Exit")
           {
               break;
           }
           else
           {
               Console.WriteLine("Neznámy príkaz.");
           }
       }
   }
}

