using System;
using System.Collections.Generic;

namespace lovehub_backend.Features.Games.Entities;

public class GuessMeQuestionsEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Question { get; set; } = string.Empty;

    public ICollection<GuessMeAnswersEntity> Answers { get; set; } = [];
}
