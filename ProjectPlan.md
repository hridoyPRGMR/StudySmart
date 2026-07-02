# Final Project Plan: **StudySmart** — AI-Powered Exam Readiness System

*(.NET + Claude MCP + Desktop App)*

---

## 1. The Problem (Validated)

Students don't fail because they lack notes — they fail because they:
- Don't know **what** to study (no weak-area visibility)
- Don't know **when** to study it (no spaced repetition)
- **Cram** last-minute instead of consistent practice
- **Re-read** notes instead of **actively recalling** them (proven to be far less effective)
- Have **no idea if they're actually ready** for the exam until it's too late

**This is the gap:** existing tools (Notion, Claude.ai, Anki) are all *manual*. The student has to do the thinking — decide what to study, when, and how. StudySmart does that thinking *for* them.

---

## 2. One-Line Pitch

> "StudySmart tells students exactly what to study, when to study it, and how ready they really are — using AI to turn raw notes into a personalized, adaptive study plan."

---

## 3. Core Value Proposition

| Instead of... | StudySmart does... |
|---|---|
| Re-reading notes passively | Forces active recall via AI-generated quizzes |
| Guessing what's important | Identifies weak topics automatically |
| Cramming before exams | Builds a spaced-repetition schedule from day 1 |
| Wondering if you're ready | Gives a **Readiness Score** before the exam |
| Manually copy-pasting into Claude.ai | Everything happens in one flow, automatically |

---

## 4. Target User & Use Case

**Primary user:** University/college students preparing for exams with a defined syllabus and timeline (2–8 weeks out).

**Core use case:**
1. Student uploads their notes/syllabus for a course
2. App breaks it into topics
3. Over the following weeks, app schedules micro-study sessions
4. Each session: quick recall quiz + explanation of weak points
5. Before the exam: mock exam + Readiness Score + final gap list

---

## 5. Feature Set

### MVP (Weeks 1–5) — build this first

| Feature | What it does | Why it matters |
|---|---|---|
| **Note ingestion** | Import notes (paste/upload) per subject | Foundation |
| **Topic extraction** | Claude breaks notes into discrete topics/concepts | Enables everything else |
| **Recall quizzes** | Claude generates active-recall questions per topic | Core learning mechanism |
| **Weak-topic detection** | Track quiz performance per topic, flag weak areas | This is the differentiator |
| **Study schedule** | Auto-generate a day-by-day plan until exam date | Removes planning burden |
| **Daily session mode** | 10–15 min guided session: review + quiz + explain | Habit formation |

### V2 — Differentiators (Weeks 6–8)

| Feature | What it does |
|---|---|
| **Spaced repetition engine** | Re-surfaces topics at scientifically optimal intervals (SM-2 algorithm) |
| **Readiness Score** | % score estimating exam preparedness, based on quiz history + recency |
| **Mock exam generator** | Claude generates a full practice exam from the syllabus |
| **Concept explainer** | "I still don't get this" → Claude explains 3 different ways (analogy, example, breakdown) |
| **Study analytics dashboard** | Time spent, retention rate, weak topics over time |

### V3 — Stretch Goals (if time allows)

- Study streaks / gamification
- Export study plan to calendar (ICS)
- Voice-based quiz mode
- Multi-subject exam-week prioritizer ("I have 3 exams in 5 days — what do I focus on?")

---

## 6. Tech Stack

```
Desktop App:     .NET MAUI (cross-platform: Windows/Mac) or WPF (Windows-only, simpler)
Backend Logic:   .NET Core (in-process, no server needed for MVP)
Local Storage:   SQLite (notes, quiz history, schedule)
AI Layer:        Claude via local MCP server (.NET-based)
Claude Access:   Claude Desktop (free) — no API cost
Scheduling:      Custom spaced-repetition algorithm (SM-2 based) in C#
```

**Why this stack:**
- Zero cost (no Claude API bills)
- Fully offline-capable except Claude calls
- .NET MAUI shows modern cross-platform skill (bonus over WPF)
- Clean separation: MCP server = AI logic, App = UI/data, both in C#

---

## 7. Architecture

```
┌─────────────────────┐
│   StudySmart App     │  (.NET MAUI/WPF UI)
│  - Note editor        │
│  - Study session view │
│  - Dashboard           │
└──────────┬───────────┘
           │
┌──────────▼───────────┐
│  Local Study Engine   │  (.NET Core)
│  - Spaced repetition   │
│  - Weak-topic tracker  │
│  - Schedule generator  │
└──────────┬───────────┘
           │
┌──────────▼───────────┐
│  Local MCP Server      │  (.NET)
│  - Topic extraction     │
│  - Quiz generation      │
│  - Concept explanation  │
│  - Mock exam generation │
└──────────┬───────────┘
           │
┌──────────▼───────────┐
│   Claude Desktop        │  (FREE)
└─────────────────────┘
           │
┌──────────▼───────────┐
│      SQLite DB           │
│  Notes / Quizzes / Scores│
└─────────────────────┘
```

---

## 8. Key Data Model

```
Subject (id, name, examDate)
Topic (id, subjectId, name, sourceNoteId, masteryScore)
Note (id, subjectId, content, createdAt)
QuizAttempt (id, topicId, question, correct, timestamp)
StudySession (id, date, topicsCovered, duration)
ReadinessSnapshot (id, subjectId, score, date)
```

This is the part that shows real engineering thinking — the spaced-repetition and mastery-tracking logic is the intellectual core of the project, not just "call Claude and show the response."

---

## 9. The Spaced Repetition Algorithm (Your Differentiator)

This is what separates StudySmart from "a Claude wrapper" — you're implementing real logic:

```csharp
public class MasteryTracker
{
    // Simplified SM-2 style algorithm
    public TopicSchedule UpdateSchedule(TopicSchedule current, bool wasCorrect)
    {
        if (wasCorrect)
        {
            current.Interval = current.Interval * current.EaseFactor;
            current.EaseFactor = Math.Min(current.EaseFactor + 0.1, 2.5);
        }
        else
        {
            current.Interval = 1; // reset — review tomorrow
            current.EaseFactor = Math.Max(current.EaseFactor - 0.2, 1.3);
        }
        current.NextReviewDate = DateTime.Now.AddDays(current.Interval);
        return current;
    }
}
```

Being able to explain *this* in an interview is worth far more than "I called an AI API."

---

## 10. Development Roadmap

| Phase | Weeks | Deliverable |
|---|---|---|
| **Setup** | 1 | .NET project, SQLite schema, local MCP server skeleton |
| **Core AI loop** | 2 | Note → topic extraction → quiz generation working end-to-end |
| **Study engine** | 3 | Spaced repetition + weak-topic tracking implemented |
| **Scheduling** | 4 | Auto-generate day-by-day study plan |
| **UI polish** | 5 | Session mode, dashboard, clean UX — **MVP done here** |
| **Readiness Score** | 6 | Algorithm + mock exam generator |
| **Analytics** | 7 | Dashboard, retention charts (use a charting lib) |
| **Testing & demo** | 8 | 5–10 beta testers, record demo video, write README |

---

## 11. How to Prove It Works (Important for Resume)

Don't just build it — **validate it**:
- Get 5–10 real students to use it for 1–2 weeks before an actual exam
- Ask them to self-report: "Did this help you feel more prepared?"
- Track: quiz accuracy improvement over time, topics mastered
- **Resume bullet becomes measurable:**
  > "Built an AI-powered study system with spaced-repetition scheduling; beta tested with 8 students, who reported 40% higher exam confidence and reduced study-planning time from ~2 hrs to <10 min per week."

That single sentence with real numbers is worth more than any feature list.

---

## 12. Resume Bullet Points (Ready to Use)

- Designed and built a desktop AI study application (.NET MAUI + local MCP server) implementing a spaced-repetition algorithm and automated weak-topic detection to personalize exam preparation
- Architected a local Model Context Protocol (MCP) server in .NET to orchestrate Claude AI for topic extraction, adaptive quiz generation, and mock exam creation
- Implemented an SM-2-based mastery tracking system to schedule review sessions based on individual retention performance
- Beta tested with [N] students, demonstrating [X]% improvement in self-reported exam readiness

---

## 13. Why This Beats the Original Idea

| Original Idea | This Plan |
|---|---|
| "Note app + Claude" | "Adaptive learning system with real algorithms" |
| No unique logic — just calls Claude | Custom spaced-repetition engine (your own code) |
| Passive (student reads notes) | Active (forced recall, tracked mastery) |
| No measurable outcome | Readiness Score + validated with real users |
| Sounds like a tutorial project | Sounds like a product with a thesis |

---