using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videosList = new List<Video>();

        Video firstVideo = new Video("Desk Setup Tour for my remote work", "TechWithKofi", 540);
        firstVideo.AddComment(new Comment("Ama Mensah", "That mechanical keyboard looks super clean."));
        firstVideo.AddComment(new Comment("David Boateng", "Been eyeing that monitor stand for months now."));
        firstVideo.AddComment(new Comment("Fatima Alhassan", "Great pacing and clear audio throughout."));
        videosList.Add(firstVideo);

        Video secondVideo = new Video("Weekend Trail Running Gear Review", "PaceAndStride", 720);
        secondVideo.AddComment(new Comment("Kwame Owusu", "How do those shoes hold up on wet rocks?"));
        secondVideo.AddComment(new Comment("Sarah Yeboah", "The hydration vest fit looks really solid."));
        secondVideo.AddComment(new Comment("Yaw Appiah", "Helpful comparison without fluff."));
        secondVideo.AddComment(new Comment("Esi Darko", "Subscribed after watching the uphill segment."));
        videosList.Add(secondVideo);

        Video thirdVideo = new Video("Home Espresso Dial-In Guide", "MorningCrema", 485);
        thirdVideo.AddComment(new Comment("Nana Agyeman", "Grind size tip fixed my sour shots today."));
        thirdVideo.AddComment(new Comment("Grace Azo Tetteh", "Clean workflow and easy to follow."));
        thirdVideo.AddComment(new Comment("Samuel Nkrumah", "Which scale model are you using under the cup?"));
        videosList.Add(thirdVideo);

        foreach (Video video in videosList)
        {
            video.DisplayVideoDetails();
        }
    }
}