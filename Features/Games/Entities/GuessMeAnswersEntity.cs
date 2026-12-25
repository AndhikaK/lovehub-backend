using System;

namespace lovehub_backend.Features.Games.Entities;

public class GuessMeAnswersEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid QuestionId { get; set; }

    public string Answer { get; set; } = string.Empty;

    public GuessMeQuestionsEntity Question = null!;
}
