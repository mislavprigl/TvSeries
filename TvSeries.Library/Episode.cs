namespace TvSeries.Library;

public class Episode
{
    const double MinScore = 0.0;
    const double MaxAllowedScore = 10.0;
    int viewerCount;
    double scoreSum;
    double maxScore;

    public Episode()
    {
        viewerCount = 0;
        scoreSum = 0.0;
        maxScore = 0.0;
    }

    public Episode(int viewerCount, double scoreSum, double maxScore)
    {
        this.viewerCount = viewerCount;
        this.scoreSum = scoreSum;
        this.maxScore = maxScore;
    }

    public void AddView(double score)
    {
        viewerCount++;
        scoreSum += score;
        if (score > maxScore)
            maxScore = score;
    }

    public double GetMaxScore()
    {
        return maxScore;
    }

    public int GetViewerCount()
    {
        return viewerCount;
    }

    public double GetAverageScore()
    {
        if (viewerCount == 0)
            return 0.0;
        return scoreSum / viewerCount;
    }
}