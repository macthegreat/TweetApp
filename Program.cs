
Console.WriteLine("======welcometo my program======");
Console.WriteLine();

var tweets = new List<string>();
var choice = string.Empty;
int tweetCounter = 0;
do
{
    Console.WriteLine("please enter your choice");
    Console.WriteLine("#1.explore tweets:");
    Console.WriteLine("#2.post Tweet:");
    Console.WriteLine("#3.exit:");
    choice = Console.ReadLine();
    if(choice is null)
    {
        Console.WriteLine("invalid choice, please enter a valid option.");
        continue;
    }
    else
    {
         Console.WriteLine($"you choose: {choice}");
    }

   

    if (choice == "1")
    {
        Console.WriteLine("here are your tweets...");
        foreach (var tweet in tweets)
        {
            Console.WriteLine(tweet);
        }

    }
    else if (choice == "2")
    {
        Console.WriteLine("how many tweets do you want to post?");
        var input = Console.ReadLine();
        int numberOfTweets = int.Parse(input);
        if (numberOfTweets <= 0)
        {
            Console.WriteLine("invalid number of tweets, please enter a positive integer.");
            continue;
        }
        for (int i = 0; i < numberOfTweets; i++)
        {
            Console.WriteLine($"enter tweet #{tweetCounter + 1}:");
            var tweet = Console.ReadLine();
            if (tweet.Length <= 0)
            {
                Console.WriteLine("tweet cannot be empty, please enter a valid tweet.");
                i--; // decrement i to allow the user to re-enter the tweet
                continue;
            }
            if (tweet.Length > 280)
            {
                Console.WriteLine("tweet is too long, please enter a tweet with 280 characters or less.");
                i--; // decrement i to allow the user to re-enter the tweet
                continue;
            }
            else
            {
                tweets.Add(tweet);

                tweetCounter++;
            }

        }
        Console.WriteLine($"{numberOfTweets} tweets posted successfully!");
    }


} while (choice != "3");

