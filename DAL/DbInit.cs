using Discussions.Models;
using Microsoft.EntityFrameworkCore;

namespace Discussions.DAL;

public class DbInit
{
    public static void Seed(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateAsyncScope();
        var context = serviceScope.ServiceProvider.GetRequiredService<DB>();

        context.Database.Migrate();

        if (context.Users.Any())
        {
            return;
        }


        var now = DateTime.Now;

        const string mckHash = "$2a$11$EcEinPLhUL0ucrc187Tb3uY9nCnL1t3LzSDkwH5htIhGZRYnaaHfi";
        const string demoHash = "$2a$11$a5AX1caVlns/eRHl5wkQeO2d2uCGS1Kwj9e5D3CK9Hb9/vMkbHYsq";

        var users = new List<User>();
        var discussions = new List<Discussion>();
        var comments = new List<Comment>();

        User NewUser(string email, string hash)
        {
            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Email = email,
                Password = hash,
            };

            users.Add(user);
            return user;
        }

        Discussion NewDiscussion(string topic, string body, User author, double hoursAgo, double? bumpedHoursAgo = null)
        {
            var discussion = new Discussion(
                Guid.NewGuid().ToString(),
                topic,
                body,
                author,
                now.AddHours(-hoursAgo),
                now.AddHours(-(bumpedHoursAgo ?? hoursAgo)));

            discussions.Add(discussion);
            return discussion;
        }

        void NewComment(Discussion discussion, User author, double hoursAgo, string text) =>
            comments.Add(new Comment(
                Guid.NewGuid().ToString(),
                discussion.Id,
                text,
                author,
                now.AddHours(-hoursAgo)));

        var mck = NewUser("mck@mail.no", mckHash);
        var john = NewUser("john@doe.com", demoHash);
        var ada = NewUser("ada@lovelace.dev", demoHash);
        var liv = NewUser("liv@nordkapp.no", demoHash);
        var omar = NewUser("omar@buildlog.io", demoHash);
        var sara = NewUser("sara@pixelpress.se", demoHash);
        var tobi = NewUser("tobi@latewatch.gg", demoHash);
        var nina = NewUser("nina@slowroast.coffee", demoHash);

        var agents = NewDiscussion(
            "Are AI agents actually useful yet?",
            "Everyone ships an agent now. Tell me where yours earns its keep, and where it falls apart.",
            mck, 36, 0.4);
        NewComment(agents, ada, 34, "Mine renames files and opens PRs. Great at tedium, useless the moment the task gets vague.");
        NewComment(agents, john, 30, "Same. The win isn't autonomy, it's that I stopped context-switching to do boring edits.");
        NewComment(agents, omar, 24, "Give it tests to run and it gets far better. Without feedback it just writes confident nonsense.");
        NewComment(agents, mck, 9, "That matches my experience. Tools beat prompting. A good tool loop beats a clever system prompt.");
        NewComment(agents, tobi, 3, "Counterpoint: I spend more time reviewing output than I saved. Net zero so far.");
        NewComment(agents, ada, 0.4, "@tobi scope it tighter. One file, one change. Big-bang runs are what burn the review budget.");

        var rust = NewDiscussion(
            "Rewrote our hot path in Rust. Was it worth it?",
            "Six weeks of work, 40% less CPU. Ask me anything, including the parts that hurt.",
            omar, 72, 2);
        NewComment(rust, john, 70, "What was the actual bottleneck? Half these rewrites are really just fixing a bad algorithm.");
        NewComment(rust, omar, 66, "Fair hit. Serialization was 60% of it, and yes, we could have fixed that in place.");
        NewComment(rust, ada, 52, "Memory ceiling is the underrated win. Our p99 stopped spiking once the GC pauses were gone.");
        NewComment(rust, sara, 20, "How long until the team was productive? That's the number managers actually want.");
        NewComment(rust, omar, 2, "Three weeks to comfortable, two months to fast. Borrow checker fights stop around week two.");

        var remote = NewDiscussion(
            "Return to office, three years later",
            "The mandates landed. Did hybrid settle into something good, or did we just stop arguing?",
            liv, 96, 5);
        NewComment(remote, nina, 92, "Two anchor days works. Five is theatre, zero makes new hires drift for months.");
        NewComment(remote, tobi, 80, "Nobody optimises the office for focus. I commute in to sit on the same calls, worse coffee.");
        NewComment(remote, mck, 48, "Our fix was making meetings remote-first even when people are in. Levels the playing field.");
        NewComment(remote, liv, 18, "That's the one thing that genuinely changed our culture. Hybrid meetings were the real problem.");
        NewComment(remote, sara, 5, "Onboarding is where remote still loses. Juniors need to overhear things to learn them.");

        var homelab = NewDiscussion(
            "Show your home lab",
            "Post the rack, the shelf, or the sad NUC in a cupboard. Bonus points for honest power bills.",
            omar, 120, 7);
        NewComment(homelab, tobi, 115, "Three mini PCs and a NAS. Pulls 45W total and runs everything my family actually uses.");
        NewComment(homelab, john, 100, "I went the other way: one big box, lots of VMs. Fewer things to patch on a Sunday.");
        NewComment(homelab, ada, 70, "Backups or it didn't happen. A lab without tested restores is just an expensive hobby.");
        NewComment(homelab, omar, 44, "Guilty. Ran restore drills last month and found two of my three backups were broken.");
        NewComment(homelab, nina, 7, "Started with a Pi running an ad blocker. Two years later there's a rack in the basement.");

        var climate = NewDiscussion(
            "Climate tech that is boring and works",
            "Less fusion hype, more heat pumps. What unglamorous thing is cutting emissions where you live?",
            liv, 54, 1.5);
        NewComment(climate, sara, 50, "District heating. Unsexy, decades old, and it quietly decarbonised my whole neighbourhood.");
        NewComment(climate, mck, 40, "Insulation. The cheapest kilowatt is the one you never needed in the first place.");
        NewComment(climate, ada, 26, "Grid-scale batteries stopped being a pilot project and started being infrastructure.");
        NewComment(climate, liv, 1.5, "This thread is the antidote to my feed. Everything here already exists and already ships.");

        var cycling = NewDiscussion(
            "Winter cycling: gear, grit, and regrets",
            "Studded tyres are non-negotiable. The rest is up for debate. What keeps you riding in January?",
            nina, 28, 0.8);
        NewComment(cycling, liv, 26, "Lobster gloves and pogies. Hands are the thing that ends rides, not legs.");
        NewComment(cycling, tobi, 21, "Two sets of lights. The spare is for when the cold kills the first one mid-commute.");
        NewComment(cycling, nina, 12, "Overdressing is the rookie mistake. Start cold, you'll be warm inside ten minutes.");
        NewComment(cycling, john, 0.8, "Just did my first icy week. Studs genuinely feel like cheating. No idea why I waited.");

        var games = NewDiscussion(
            "Indie games that respect your time",
            "Under twenty hours, no battle pass, no daily login. Drop your best recommendations.",
            tobi, 60, 3.5);
        NewComment(games, sara, 58, "Outer Wilds. One playthrough, no filler, and the ending stays with you for weeks.");
        NewComment(games, mck, 46, "Tunic. Finishable in a weekend and the manual gimmick is worth the price alone.");
        NewComment(games, ada, 33, "Chants of Sennaar if you like puzzles. Hollow Knight if you lied about the twenty hours.");
        NewComment(games, tobi, 16, "Adding all of these. The common thread is: designed to end, not to retain.");
        NewComment(games, nina, 3.5, "A Short Hike. Ninety minutes, zero stress, and I think about it constantly.");

        var coffee = NewDiscussion(
            "Stop buying gear, start weighing things",
            "A cheap grinder and a scale beat an expensive machine. Fight me, politely, with data.",
            nina, 150, 11);
        NewComment(coffee, omar, 146, "Agreed on the scale. Disagree on the grinder: that's where money actually shows up.");
        NewComment(coffee, john, 130, "Fresh beans outrank both. No machine saves coffee roasted four months ago.");
        NewComment(coffee, nina, 90, "True, and the hardest part to fix if you don't live near a roaster.");
        NewComment(coffee, sara, 11, "Switched to weighing in and out last month. Same gear, dramatically more consistent cups.");

        var design = NewDiscussion(
            "Design systems nobody wants to maintain",
            "Year one it's a gift. Year three it's a tax. How do you keep one alive without a dedicated team?",
            sara, 44, 1.2);
        NewComment(design, ada, 42, "Fewer components. Every one you add is a promise to support it forever.");
        NewComment(design, mck, 36, "Version it like a real product, with a changelog and deprecations. Treat consumers as users.");
        NewComment(design, sara, 25, "The failure mode for us was forking. Three teams, three button components, zero conversation.");
        NewComment(design, liv, 1.2, "Office hours fixed that for us. One hour a week beat every governance doc we wrote.");

        var money = NewDiscussion(
            "Boring personal finance wins",
            "No crypto, no stock picks. Just the dull habits that quietly moved the needle for you.",
            john, 200, 14);
        NewComment(money, liv, 195, "Automating the transfer on payday. I never saw the money, so I never budgeted around it.");
        NewComment(money, tobi, 170, "Cancelling subscriptions once a year. Found 2,400 kroner of things I'd forgotten about.");
        NewComment(money, nina, 120, "Index funds and then genuinely not looking. The not-looking part is the hard skill.");
        NewComment(money, john, 14, "Every answer here is a habit, not a product. That's the whole thread summarised.");

        var photos = NewDiscussion(
            "Your phone is a real camera now",
            "Where does dedicated gear still win, and where is it nostalgia and heavy bags?",
            sara, 88, 6);
        NewComment(photos, mck, 84, "Low light and fast kids. Everything else, the phone wins on the fact it's with me.");
        NewComment(photos, ada, 62, "Reach. No computational trick replaces a real 200mm when you're far from the subject.");
        NewComment(photos, sara, 30, "The honest answer is the best camera won the argument years ago and we're grieving.");
        NewComment(photos, omar, 6, "I still shoot film monthly, purely because 36 frames makes me think before pressing.");

        var running = NewDiscussion(
            "Slow runs are the whole point",
            "Everyone discovers zone two, then runs too hard anyway. How did you learn to actually go easy?",
            liv, 64, 4);
        NewComment(running, nina, 60, "Running with someone slower than me. Ego management is the real training stimulus.");
        NewComment(running, john, 50, "Nose breathing as the limiter. If I can't, I'm going too fast. Crude but it works.");
        NewComment(running, tobi, 22, "Took me a year to stop treating every run as a test. Injuries taught what plans couldn't.");
        NewComment(running, liv, 4, "Six months of slow and my easy pace dropped a minute. Infuriating that it just works.");

        var keyboards = NewDiscussion(
            "The keyboard rabbit hole has no floor",
            "Started with a mechanical. Now I'm lubing switches at midnight. Tell me where yours ended.",
            tobi, 110, 9);
        NewComment(keyboards, omar, 105, "Ended at a 65% with stock switches. The enthusiasm ran out faster than the budget.");
        NewComment(keyboards, ada, 92, "Split ergo, and my wrists genuinely stopped hurting. Layers took a month to stop fighting.");
        NewComment(keyboards, mck, 55, "I type faster on my laptop keyboard. I own four others. The hobby is not about typing.");
        NewComment(keyboards, tobi, 9, "Most honest answer in the thread. We're building desk toys and calling it ergonomics.");

        var books = NewDiscussion(
            "Books you reread, and why",
            "Not the ones you recommend at parties. The ones you open again when life gets loud.",
            ada, 170, 13);
        NewComment(books, sara, 165, "The Dispossessed. Different book in my twenties than in my thirties, same pages.");
        NewComment(books, john, 140, "Gatsby, once a year. It gets sadder and better every time, which feels like the trick.");
        NewComment(books, nina, 96, "Pratchett, when things are bad. Comfort that doesn't condescend is rare.");
        NewComment(books, ada, 13, "Half of these are books about disappointment. Says something about rereading, I think.");

        var cooking = NewDiscussion(
            "One-pan dinners that aren't sad",
            "Weeknight constraints: one pan, under 30 minutes, and ingredients you already own.",
            nina, 30, 1);
        NewComment(cooking, liv, 28, "Sheet pan sausage, potatoes, whatever vegetable is dying in the drawer. Hot oven, no stirring.");
        NewComment(cooking, mck, 20, "Crispy rice with an egg on top. Leftovers go in, dinner comes out, nobody asks questions.");
        NewComment(cooking, tobi, 1, "The secret is acid at the end. Lemon or vinegar makes lazy food taste deliberate.");

        var incidents = NewDiscussion(
            "Best postmortem you've ever read",
            "Blameless, specific, genuinely useful. Share the write-ups that changed how you build things.",
            mck, 132, 10);
        NewComment(incidents, omar, 128, "Anything with a timeline in UTC and no names. The format does half the cultural work.");
        NewComment(incidents, ada, 115, "Ours got better when we banned the phrase 'human error' from the template entirely.");
        NewComment(incidents, john, 75, "The good ones admit what they still don't understand. That honesty is the useful part.");
        NewComment(incidents, mck, 10, "Agreed. A postmortem with no open questions usually means nobody looked hard enough.");

        context.AddRange(users);
        context.AddRange(discussions);
        context.AddRange(comments);
        context.SaveChanges();
    }
}
