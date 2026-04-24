
using System;
using System.Collections.Generic;
using System.Linq;

public class WordService
{
        private HashSet<string> validGuessWords = new HashSet<string>
    {
        "about", "other", "which", "their", "there",
        "first", "could", "sound", "great", "again",
        "still", "every", "small", "found", "those",
        "never", "under", "might", "while", "house",
        "world", "power", "right", "place", "think",
        "group", "point", "heart", "happy", "bring"
    };
    private Dictionary<string, string> words = new Dictionary<string, string>
    {

        { "vivid", "bright intense" },
        { "cynic", "critical thinker" },
        { "prism", "light splitter" },
        { "abide", "accept endure" },
        { "blunt", "not sharp" },
        { "crisp", "fresh firm" },
        { "dwell", "live reside" },
        { "eager", "keen excited" },
        { "faint", "weak slight" },
        { "glide", "smooth move" },
        { "haste", "quick speed" },
        { "inert", "no activity" },
        { "jolly", "happy cheerful" },
        { "kneel", "bend knee" },
        { "latch", "door fastener" },
        { "mimic", "copy imitate" },
        { "noble", "high status" },
        { "overt", "open clear" },
        { "pious", "deeply religious" },
        { "quash", "suppress forcefully" },
        { "risky", "danger possible" },
        { "slyly", "secret manner" },
        { "truce", "peace agreement" },
        { "unify", "make one" },
        { "vague", "not clear" },
        { "witty", "clever funny" },
        { "yearn", "deep desire" },
        { "zonal", "area related" },
        { "civic", "public related" },
        { "dizzy", "light headed" },
        { "ethic", "moral principle" },
        { "flair", "natural talent" },
        { "gloom", "dark sadness" },
        { "nymph", "nature spirit" },
        { "psalm", "sacred song" },
        { "quell", "calm suppress" },
        { "smirk", "half smile" },
        { "wreak", "cause damage" },
    };

    private Random rand = new Random();

    public string GetRandomWord()
    {
        var keys = words.Keys.ToList();
        return keys[rand.Next(keys.Count)];
    }

        public bool IsAnswerWord(string word)
    {
        return words.ContainsKey(word);
    }

    public bool IsValidGuess(string guess)
    {
        return words.ContainsKey(guess) || validGuessWords.Contains(guess);
    }

    public string GetMeaning(string word)
    {
        return words.ContainsKey(word) ? words[word] : "Meaning not found.";
    }

    public List<string> GetHintWords(string guess, string target)
    {
        return words.Keys.Where(word =>
        {
            for (int i = 0; i < 5; i++)
            {
                if (guess[i] == target[i] && word[i] != guess[i])
                    return false;

                if (target.Contains(guess[i]) && !word.Contains(guess[i]))
                    return false;
            }
            return true;
        }).Take(3).ToList();
    }
}