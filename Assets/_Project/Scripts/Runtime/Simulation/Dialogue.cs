namespace LifeSimulation.Simulation
{
    public static class Dialogue
    {
        public static string Greet(string profile, string level, bool coolingDown)
        {
            if (coolingDown)
            {
                return "On s'est déjà dit bonjour.";
            }

            if (level == "Conflit")
            {
                return "Pas maintenant.";
            }

            if (level == "Meilleur ami")
            {
                return "Tu es toujours le bienvenu.";
            }

            if (level == "Ami")
            {
                return "Content de te revoir.";
            }

            switch (profile)
            {
                case "Famille Moreau":
                    return "Bienvenue dans le quartier.";
                case "Personne âgée":
                    return "Le temps est doux, aujourd'hui.";
                case "Enfant":
                    return "Tu veux jouer plus tard ?";
                case "Barista":
                    return "Le café est chaud.";
                case "Épicier":
                    return "Passe à l'épicerie quand tu veux.";
                case "Bibliothécaire":
                    return "La bibliothèque est ouverte.";
                case "Résident":
                    return "Belle journée pour se promener.";
                default:
                    return "Bonjour.";
            }
        }
    }
}
