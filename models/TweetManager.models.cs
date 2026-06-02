public class TweetManager()
{
    string[] tweets = new string[10];
    public int tweetCounter = 0;

    public string[] GetTweets()
    {
        return tweets;
    }

    public void PostTweet(string tweet)
    {
        if (tweet?.Length <= 0)
        {
            Console.WriteLine("tweet cannot be empty, please enter a valid tweet.");
            return;
        }
        if (tweet?.Length > 280)
        {
            Console.WriteLine("tweet is too long, please enter a tweet with 280 characters or less.");
            return;
        }
        else
        {
            tweets[tweetCounter] = tweet?.Trim() ?? string.Empty;
            tweetCounter++;
            Console.WriteLine("tweet posted successfully!");
        }
    }
    

}