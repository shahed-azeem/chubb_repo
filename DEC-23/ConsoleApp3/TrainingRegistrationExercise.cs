using System;
using System.Collections.Generic;

public class TrainingRegistrationExercise
{
    public Dictionary<string, HashSet<string>> Courses =
        new Dictionary<string, HashSet<string>>();

    public void RegisterParticipant(string courseName, string participant)
    {
        if (Courses.ContainsKey(courseName) == false)
        {
            Console.WriteLine("Course " + courseName + " was not found.");
        }
        else if (participant == "")
        {
            Console.WriteLine("Participant name cannot be empty.");
        }
        else if (Courses[courseName].Contains(participant))
        {
            Console.WriteLine(participant + " is already registered for " + courseName + ".");
        }
        else
        {
            Courses[courseName].Add(participant);
            Console.WriteLine("Registered " + participant + " for " + courseName + ".");
        }
    }

    public void RemoveParticipant(string courseName, string participant)
    {
        if (Courses.ContainsKey(courseName) == false)
        {
            Console.WriteLine("Course " + courseName + " was not found.");
        }
        else if (Courses[courseName].Contains(participant) == false)
        {
            Console.WriteLine(participant + " was not registered for " + courseName + ".");
        }
        else
        {
            Courses[courseName].Remove(participant);
            Console.WriteLine("Removed " + participant + " from " + courseName + ".");
        }
    }

    public void DisplayUniqueParticipants()
    {
        HashSet<string> allParticipants = GetAllParticipants();
        DisplayParticipants(allParticipants);
    }

    public void DisplayParticipantsInBothCourses(string firstCourse, string secondCourse)
    {
        if (Courses.ContainsKey(firstCourse) == false ||
            Courses.ContainsKey(secondCourse) == false)
        {
            Console.WriteLine("One or both courses were not found.");
            return;
        }

        HashSet<string> participants = new HashSet<string>();
        foreach (string participant in Courses[firstCourse])
        {
            if (Courses[secondCourse].Contains(participant))
            {
                participants.Add(participant);
            }
        }

        DisplayParticipants(participants);
    }

    public void DisplayParticipantsInAllThreeCourses(
        string firstCourse,
        string secondCourse,
        string thirdCourse)
    {
        if (Courses.ContainsKey(firstCourse) == false ||
            Courses.ContainsKey(secondCourse) == false ||
            Courses.ContainsKey(thirdCourse) == false)
        {
            Console.WriteLine("One or more courses were not found.");
            return;
        }

        HashSet<string> participants = new HashSet<string>();
        foreach (string participant in Courses[firstCourse])
        {
            if (Courses[secondCourse].Contains(participant) &&
                Courses[thirdCourse].Contains(participant))
            {
                participants.Add(participant);
            }
        }

        DisplayParticipants(participants);
    }

    public void DisplayCourseParticipantCounts()
    {
        foreach (KeyValuePair<string, HashSet<string>> course in Courses)
        {
            Console.WriteLine(course.Key + ": " + course.Value.Count);
        }
    }

    public void DisplayUniqueParticipantCount()
    {
        HashSet<string> allParticipants = GetAllParticipants();
        Console.WriteLine(allParticipants.Count);
    }

    private HashSet<string> GetAllParticipants()
    {
        HashSet<string> allParticipants = new HashSet<string>();
        foreach (KeyValuePair<string, HashSet<string>> course in Courses)
        {
            foreach (string participant in course.Value)
            {
                allParticipants.Add(participant);
            }
        }

        return allParticipants;
    }

    private void DisplayParticipants(HashSet<string> participants)
    {
        if (participants.Count == 0)
        {
            Console.WriteLine("None.");
            return;
        }

        bool firstParticipant = true;
        foreach (string participant in participants)
        {
            if (firstParticipant == false)
            {
                Console.Write(", ");
            }

            Console.Write(participant);
            firstParticipant = false;
        }

        Console.WriteLine();
    }
}
