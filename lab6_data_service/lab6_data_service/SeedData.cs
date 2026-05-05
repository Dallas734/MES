using lab6_data_service.Data;
using lab6_data_service.Data.Entities;

namespace lab6_data_service;
public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        if (db.Plants.Any())
            return;

        var plantId = Guid.NewGuid();

        var plant = new PlantEntity
        {
            Id = plantId,
            Name = "Lab7 Plant - 3 nodes / 7 flows"
        };

        db.Plants.Add(plant);

        db.Nodes.AddRange(
            // Source
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "SRC_X1",
                Label = "SRC_X1",
                Type = "source",
                X = 20,
                Y = 120
            },

            // Balance nodes
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "N1",
                Label = "1",
                Type = "balance",
                X = 180,
                Y = 120
            },
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "N2",
                Label = "2",
                Type = "balance",
                X = 420,
                Y = 120
            },
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "N3",
                Label = "3",
                Type = "balance",
                X = 660,
                Y = 120
            },

            // Sinks
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "SNK_X2",
                Label = "SNK_X2",
                Type = "sink",
                X = 180,
                Y = 280
            },
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "SNK_X4",
                Label = "SNK_X4",
                Type = "sink",
                X = 420,
                Y = 20
            },
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "SNK_X6",
                Label = "SNK_X6",
                Type = "sink",
                X = 660,
                Y = 20
            },
            new NodeEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "SNK_X7",
                Label = "SNK_X7",
                Type = "sink",
                X = 660,
                Y = 280
            }
        );

        db.Flows.AddRange(
            new FlowEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "X1",
                FromNodeCode = "SRC_X1",
                ToNodeCode = "N1",
                Min = 0,
                Max = 10000,
                DefaultTolerance = 0.200
            },
            new FlowEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "X2",
                FromNodeCode = "N1",
                ToNodeCode = "SNK_X2",
                Min = 0,
                Max = 10000,
                DefaultTolerance = 0.121
            },
            new FlowEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "X3",
                FromNodeCode = "N1",
                ToNodeCode = "N2",
                Min = 0,
                Max = 10000,
                DefaultTolerance = 0.683
            },
            new FlowEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "X4",
                FromNodeCode = "N2",
                ToNodeCode = "SNK_X4",
                Min = 0,
                Max = 10000,
                DefaultTolerance = 0.040
            },
            new FlowEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "X5",
                FromNodeCode = "N2",
                ToNodeCode = "N3",
                Min = 0,
                Max = 10000,
                DefaultTolerance = 0.102
            },
            new FlowEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "X6",
                FromNodeCode = "N3",
                ToNodeCode = "SNK_X6",
                Min = 0,
                Max = 10000,
                DefaultTolerance = 0.081
            },
            new FlowEntity
            {
                Id = Guid.NewGuid(),
                PlantId = plantId,
                Code = "X7",
                FromNodeCode = "N3",
                ToNodeCode = "SNK_X7",
                Min = 0,
                Max = 10000,
                DefaultTolerance = 0.020
            }
        );

        var periodCorrectId = Guid.NewGuid();
        var periodGrossErrorId = Guid.NewGuid();
        var periodMissingMeasurementsId = Guid.NewGuid();
        var periodStrongConflictId = Guid.NewGuid();

        db.Periods.AddRange(
            new PeriodEntity
            {
                Id = periodCorrectId,
                PlantId = plantId,
                Name = "Period 1 - Correct",
                StartedAt = DateTime.UtcNow.AddHours(-4),
                EndedAt = DateTime.UtcNow.AddHours(-3)
            },
            new PeriodEntity
            {
                Id = periodGrossErrorId,
                PlantId = plantId,
                Name = "Period 2 - Gross Error Example",
                StartedAt = DateTime.UtcNow.AddHours(-3),
                EndedAt = DateTime.UtcNow.AddHours(-2)
            },
            new PeriodEntity
            {
                Id = periodMissingMeasurementsId,
                PlantId = plantId,
                Name = "Period 3 - Missing Measurements Example",
                StartedAt = DateTime.UtcNow.AddHours(-2),
                EndedAt = DateTime.UtcNow.AddHours(-1)
            },
            new PeriodEntity
            {
                Id = periodStrongConflictId,
                PlantId = plantId,
                Name = "Period 4 - Strong Conflict Example",
                StartedAt = DateTime.UtcNow.AddHours(-1),
                EndedAt = DateTime.UtcNow
            }
        );

        db.Measurements.AddRange(
            // =========================
            // Period 1 - Correct
            // =========================
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodCorrectId,
                FlowCode = "X1",
                Value = 10.005,
                Tolerance = 0.200,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodCorrectId,
                FlowCode = "X2",
                Value = 3.033,
                Tolerance = 0.121,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodCorrectId,
                FlowCode = "X3",
                Value = 6.831,
                Tolerance = 0.683,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodCorrectId,
                FlowCode = "X4",
                Value = 1.985,
                Tolerance = 0.040,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodCorrectId,
                FlowCode = "X5",
                Value = 5.093,
                Tolerance = 0.102,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodCorrectId,
                FlowCode = "X6",
                Value = 4.057,
                Tolerance = 0.081,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodCorrectId,
                FlowCode = "X7",
                Value = 0.991,
                Tolerance = 0.020,
                Active = true
            },

            // =========================
            // Period 2 - Gross Error Example
            // Баланс еще может быть найден,
            // но GT должен быть плохим
            // =========================
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodGrossErrorId,
                FlowCode = "X1",
                Value = 10.005,
                Tolerance = 0.200,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodGrossErrorId,
                FlowCode = "X2",
                Value = 1.000,
                Tolerance = 0.121,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodGrossErrorId,
                FlowCode = "X3",
                Value = 2.000,
                Tolerance = 0.683,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodGrossErrorId,
                FlowCode = "X4",
                Value = 7.500,
                Tolerance = 0.040,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodGrossErrorId,
                FlowCode = "X5",
                Value = 4.000,
                Tolerance = 0.102,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodGrossErrorId,
                FlowCode = "X6",
                Value = 0.200,
                Tolerance = 0.081,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodGrossErrorId,
                FlowCode = "X7",
                Value = 0.100,
                Tolerance = 0.020,
                Active = true
            },

            // =========================
            // Period 3 - Missing Measurements Example
            // Часть потоков неизмеряемые
            // =========================
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodMissingMeasurementsId,
                FlowCode = "X1",
                Value = 10.005,
                Tolerance = 0.200,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodMissingMeasurementsId,
                FlowCode = "X2",
                Value = 3.033,
                Tolerance = 0.121,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodMissingMeasurementsId,
                FlowCode = "X3",
                Value = 6.831,
                Tolerance = 0.683,
                Active = false
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodMissingMeasurementsId,
                FlowCode = "X4",
                Value = 1.985,
                Tolerance = 0.040,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodMissingMeasurementsId,
                FlowCode = "X5",
                Value = 5.093,
                Tolerance = 0.102,
                Active = false
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodMissingMeasurementsId,
                FlowCode = "X6",
                Value = 4.057,
                Tolerance = 0.081,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodMissingMeasurementsId,
                FlowCode = "X7",
                Value = 0.991,
                Tolerance = 0.020,
                Active = false
            },

            // =========================
            // Period 4 - Strong Conflict Example
            // Очень сильный конфликт измерений
            // =========================
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodStrongConflictId,
                FlowCode = "X1",
                Value = 50.000,
                Tolerance = 0.200,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodStrongConflictId,
                FlowCode = "X2",
                Value = 1.000,
                Tolerance = 0.121,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodStrongConflictId,
                FlowCode = "X3",
                Value = 1.000,
                Tolerance = 0.683,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodStrongConflictId,
                FlowCode = "X4",
                Value = 20.000,
                Tolerance = 0.040,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodStrongConflictId,
                FlowCode = "X5",
                Value = 15.000,
                Tolerance = 0.102,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodStrongConflictId,
                FlowCode = "X6",
                Value = 40.000,
                Tolerance = 0.081,
                Active = true
            },
            new MeasurementEntity
            {
                Id = Guid.NewGuid(),
                PeriodId = periodStrongConflictId,
                FlowCode = "X7",
                Value = 30.000,
                Tolerance = 0.020,
                Active = true
            }
        );

        await db.SaveChangesAsync();
    }
}

