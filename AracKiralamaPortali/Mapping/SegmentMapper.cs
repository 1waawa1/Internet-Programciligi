using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Mapping
{
    public static class SegmentMapper
    {
        public static Segment ToEntity(SegmentModel model)
        {
            return new Segment { Name = model.Name.Trim(), Description = model.Description, IsActive = model.IsActive };
        }

        public static SegmentModel ToViewModel(Segment segment)
        {
            return new SegmentModel { Id = segment.Id, Name = segment.Name, Description = segment.Description, IsActive = segment.IsActive };
        }

        public static void MapToEntity(SegmentModel model, Segment segment)
        {
            segment.Name = model.Name.Trim();
            segment.Description = model.Description;
            segment.IsActive = model.IsActive;
        }
    }
}
