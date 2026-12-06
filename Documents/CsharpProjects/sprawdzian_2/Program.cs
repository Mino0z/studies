#nullable disable
using System;
using System.Collections.Generic;
namespace FiguryLib{
class Program
{
    /* ZADANIE 1
    public static void Analyze(string logs)
    {
        Dictionary<string, HashSet<string>> userLogins = new Dictionary<string, HashSet<string>>();
        HashSet<string> allDates = new HashSet<string>();

        string[] lines = logs.Split('\n');
        foreach (string line in lines)
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 4) continue; // Upewniamy się, że mamy pełne dane

            string date = parts[0];
            string username = parts[2];

            allDates.Add(date);
            if (!userLogins.ContainsKey(username))
                userLogins[username] = new HashSet<string>();

            userLogins[username].Add(date);
        }

        SortedSet<string> validUsers = new SortedSet<string>();
        foreach (var entry in userLogins)
        {
            if (entry.Value.Count == allDates.Count) // użytkownik logował się przynajmniej raz dziennie
                validUsers.Add(entry.Key);
        }

        Console.WriteLine(validUsers.Count > 0 ? string.Join(", ", validUsers) : "empty");
    }

    static void Main()
    {
        string logs = @"2021-06-10 5:20 mirek 180.40.41.120
                        2021-06-10 10:20 adam 80.40.41.120
                        2021-06-10 10:21 admin 192.168.4.10
                        2021-06-11 8:09 maciek 149.40.53.12
                        2021-06-11 8:10 adam 80.40.41.120
                        2021-06-11 18:10 mirek 180.40.41.120";
        Analyze(logs);
    }
    */

    /* ZADANIE 2
    public class Player {
        private string _name;
        public string Name { 
        get => _name;
        set{
            string formatedName = value.Trim()
                                        .ToLower()
                                        .Where(c => (c >= 'a' && c <= 'z') || c >= '0' && c <= '9')
                                        .Aggregate("", (current, c) => current + c);

            if (formatedName.Length < 3 ){ 
                 throw new ArgumentException("Wrong name!");
                
            }
            else{
                _name = formatedName;
            }
        
        } 
        } 
        private string _password;
        public string Password { get => _password; set {
            if (value.Length < 8 || value.Length >16) throw new ArgumentException("Wrong password");
            bool hasUpper = value.Any(char.IsUpper);
            bool hasLower = value.Any(char.IsLower);
            bool hasDigit = value.Any(char.IsDigit);
            bool hasSpecial = value.Any(c => !char.IsLetterOrDigit(c));
            if (!(hasUpper && hasLower && hasDigit && hasSpecial)) throw new ArgumentException("Wrong password");
            string formatedpassword = value.Trim();
            _password = formatedpassword;

        } }
        private int _bestScore;
        public int bestScore { get => _bestScore; set{
            if (value < 0 || value > 100) throw new ArgumentOutOfRangeException("Wrong value");
            _bestScore = value;
        } }
        private int _lastScore;
        public int lastScore { get => _lastScore; set{
            if (value < 0 || value > 100) throw new ArgumentOutOfRangeException("Wrong value");
            
            _lastScore = value;
        } }
        private double _totalScore;
        private int _scoreCount;
        
        public double avgScore => _scoreCount > 0 ? Math.Round(_totalScore / _scoreCount, 1) : 0;

        public Player(string name, string password) {
            Name = name;
            Password = password;
            bestScore = 0;
            lastScore = 0;
            
        }
        public bool ChangePassword(string oldPassword, string newPassword) {
            if (oldPassword != Password) return false;
            Password = newPassword;
            return true;
        }
        public bool VerifyPassword(string password) {
            return password == Password ? true : false;
        }
        public void AddScore(int currentScore) {
            if(currentScore < 0 || currentScore > 100) throw new ArgumentOutOfRangeException("Wrong value!");    
            lastScore = currentScore;
            if (currentScore > bestScore) bestScore = currentScore;
            _totalScore += currentScore;
            
            _scoreCount++;
        }
        public bool TryAddScore(int currentScore){
            if(currentScore < 0 || currentScore > 100) return false;
            
            lastScore = currentScore;
            bestScore = Math.Max(bestScore, currentScore);
            _totalScore += currentScore;
            
            _scoreCount++;

            return true;
        }
        public override string ToString() {
            return $"Name: {Name}, Score: last={lastScore} best={bestScore}, avg={avgScore.ToString("F1")}";
        }
    }

    public static void Main(){
        Player p = new Player(name: "molenda", password: "AbCd#123!");
        p.AddScore(22);
        p.AddScore(41);
        Console.WriteLine(p);
        p.Name = "kmol9";
        p.ChangePassword(oldPassword: "AbCd#123!", newPassword: "a123*!BC" );
        Console.WriteLine(p.TryAddScore(32));
        Console.WriteLine(p);
    }
    */

    public interface IMierzalna1D
    {
        double Dlugosc { get; }
    }

    public interface IMierzalna2D : IMierzalna1D
    {
        double Pole { get; }
        double Obwod { get; }
    }

    abstract public class Figura
    {
        public virtual ConsoleColor DefaultColor { get; protected set; } = ConsoleColor.Black;
        // wypisuje na konsolę figurę
        public virtual void Rysuj()
        {
            Console.ResetColor();
            Console.ForegroundColor = this.DefaultColor;
            Console.WriteLine(this);
            Console.ResetColor();
        }
    }

    // immutable
    public class Punkt : Figura, IEquatable<Punkt>
    {
        public readonly int X, Y;
        public Punkt(int x = 0, int y = 0) { X = x; Y = y; }
        public override string ToString() => $"P({X}, {Y})";
        public bool Equals(Punkt other) =>
            other != null && X == other.X && Y == other.Y;
    }

    public class Odcinek : Figura, IMierzalna1D, IEquatable<Odcinek>
    {
        public Punkt P1 { get; private set; }
        public Punkt P2 { get; private set; }

        public Odcinek() : this(new Punkt(), new Punkt())
        { }

        public Odcinek(Punkt p1, Punkt p2)
        {
            if (p1 is null || p2 is null)
                throw new ArgumentException("Punkt nie może być null");
            P1 = p1; P2 = p2;
            DefaultColor = ConsoleColor.Blue;
        }

        public double Dlugosc =>
            Math.Round(Math.Sqrt((P2.X - P1.X) * (P2.X - P1.X) + (P2.Y - P1.Y) * (P2.Y - P1.Y)), 2);

        public override string ToString() => $"L({P1}, {P2})";

        public override void Rysuj()
        {
            Console.ResetColor();
            Console.ForegroundColor = this.DefaultColor;
            Console.WriteLine(this + $" dlugosc={Dlugosc:F2}");
            Console.ResetColor();
        }

        public bool Equals(Odcinek other) =>
            other != null && P1 == other.P1 && P2 == other.P2;
    }
    public class Okrag : Figura, IMierzalna1D
    {   
        private Punkt _srodek;
        private int _promien;
        public Punkt Srodek { 
        get 
        { 
            return _srodek;
        } 
        set
        {
            if (value == null) throw new ArgumentException("Punkt nie moze byc null");
            _srodek = value;
        } }
        public int Promien { 
        get
        {
            return _promien;
        } 
        set{
            _promien = value < 0 ? 0 : value;
        }
        }
        public double Dlugosc => 2 * Math.PI * Promien;

        public Okrag(Punkt srodek, int promien = 1){
            Srodek = srodek;
            Promien = promien;
        }
        public override ConsoleColor DefaultColor { get; protected set; } = ConsoleColor.Cyan;
        public override string ToString(){
            return $"O({Srodek}, r={Promien})";
        }
        public override void Rysuj(){
            Console.WriteLine($"O({Srodek}, {Promien}) dlugosc={Dlugosc.ToString("F2")}");
        } 
    }
    public class Kolo : Okrag, IMierzalna2D{
        public override ConsoleColor DefaultColor { get; protected set; } = ConsoleColor.Red;
        public double Pole => Math.PI * Math.Pow(Promien, 2);
        public double Obwod => 2 * Math.PI * Promien;
        public Kolo(Punkt srodek, int promien = 2) : base(srodek, promien) { 

        }
        public override string ToString(){
            return $"K({Srodek},{Promien})";
        }
        public override void Rysuj(){
            Console.WriteLine($"K({Srodek},{Promien}), obwod={Obwod.ToString("F2")}, pole={Pole.ToString("F2")}");
        }
    }
    public class Ekran
    {
        private List<Figura> figury = new List<Figura>();
        public void Dodaj(Figura f) => figury.Add(f);
        public void Usun(Figura f) => figury.Remove(f);
        public void Rysuj() => figury.ForEach(f => f.Rysuj());

        public double SumarycznaDlugosc(){
            double lengthSum = 0;
            foreach (var figura in figury)
            {
                if (figura is IMierzalna1D)
                {
                    lengthSum += ((IMierzalna1D)figura).Dlugosc;
                }
            }
            return Math.Round(lengthSum,2);

        }
        public double SumarycznePole(){
            double fieldSum = 0;
            foreach (var figura in figury)
            {
                if (figura is IMierzalna2D)
                {
                    fieldSum += ((IMierzalna2D)figura).Pole;
                }
            }
            return Math.Round(fieldSum,2);
        }
    }
    public static void Main(){
        Okrag o;
        try{
            o = new Okrag(null, -1);
            Console.WriteLine(o);
        }
        catch(ArgumentException e){
            Console.WriteLine(e.Message);
        }

        o = new Okrag(new Punkt(1,1),1);
        Console.WriteLine(o);
        o.Srodek = new Punkt(0,0);
        o.Promien = 5;
        o.Rysuj();
        o.Promien = -1;
        o.Rysuj();

        Kolo k;
        try{
            k = new Kolo(null, -1);
            Console.WriteLine(k);
        }
        catch(ArgumentException e){
            Console.WriteLine(e.Message);
        }

        k = new Kolo(new Punkt(1,1),1);
        Console.WriteLine(k);
        k.Srodek = new Punkt(0,0);
        k.Promien = 5;
        k.Rysuj();
        k.Promien = -1;
        k.Rysuj();
    }
}
}
