namespace CleanCoding.ClassStructureExercise
{
    // Eine Klasse, die viel zu viele Verantwortungen hat:
    // - User laden
    // - User validieren
    // - Passwörter hashen
    // - Logging
    // - Statistiken berechnen
    // - UI-Formatierung
    public class UserManager
    {
        // ---- schlechte Kapselung ----
        public List<User> users = new List<User>();
        public string lastLogMessage = "";

        // ---- gemischte Methoden (alles auf einer Ebene) ----

        public void LoadUsersFromFile(string path)
        {
            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split(';');
                var user = new User(parts[0], parts[1]);
                users.Add(user);
            }

            lastLogMessage = "Users loaded";
        }

        public bool ValidateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name)) return false;
            if (!user.Email.Contains("@")) return false;

            return true;
        }

        public string HashPassword(string password)
        {
            return Convert.ToBase64String(
                System.Text.Encoding.UTF8.GetBytes(password)
            );
        }

        public void Log(string message)
        {
            lastLogMessage = DateTime.Now + ": " + message;
        }

        public int CountAdmins()
        {
            return users.Count(u => u.Email.EndsWith("@admin.com"));
        }

        public string RenderUserForUi(User user)
        {
            return $"[{user.Name}] <{user.Email}>";
        }
    }

    public class User
    {
        public string Name;
        public string Email;

        public User(string n, string e)
        {
            Name = n;
            Email = e;
        }
    }
}
