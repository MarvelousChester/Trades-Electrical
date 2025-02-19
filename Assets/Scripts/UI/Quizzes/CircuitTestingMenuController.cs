using VARLab.CloudSave;
using Newtonsoft.Json;
using UnityEngine;

namespace VARLab.TradesElectrical
{
    /// <summary>
    /// </summary>
    [CloudSaved]
    [JsonObject(MemberSerialization.OptIn)]
    public class CircuitTestingMenuController : QuizMenuController
    {
        // Json saved field
        [JsonProperty] private bool isCircuitTestingQuizCompleted;

        [SerializeField] private CloudSaveAdapter cloudSaveAdapter;

        // Instructions
        private const string Cat1InstructionsText = "Question about circuit testing";
        private const string Cat2InstructionsText = "Question about circuit testing";
        private const string Cat3InstructionsText = "Question about circuit testing";

        // Initial menu information
        private const string HeaderText = "Circuit Testing";
        private const string BackButtonText = "Task List Menu";
        private const string Category1Text = "Question 1";
        private const string Category2Text = "Question 2";
        private const string Category3Text = "Question 3";

        // Selection options content
        private const string Cat0ButtonAText = "Correct Option";
        private const string Cat0ButtonBText = "Incorrect Option";
        private const string Cat0ButtonCText = "Incorrect Option";
        private const string Cat1ButtonAText = "Incorrect Option";
        private const string Cat1ButtonBText = "Correct Option";
        private const string Cat1ButtonCText = "Incorrect Option";
        private const string Cat2ButtonAText = "Incorrect Option";
        private const string Cat2ButtonBText = "Incorrect Option";
        private const string Cat2ButtonCText = "Correct Option";

        // Toast feedback messages (Placeholder feedback for now)
        private const string Feedback =
            "That is the incorrect Option";

        // Override to enable third category
        protected override bool HasThirdCategory => true;

        // Overriden setup functionality
        protected override void ConfigureInformationFields()
        {
            InstructionsTextCategory1 = Cat1InstructionsText;
            InstructionsTextCategory2 = Cat2InstructionsText;
            InstructionsTextCategory3 = Cat3InstructionsText;

            HeaderLabelText = HeaderText;
            BackButtonLabelText = BackButtonText;
            FirstStepText = Category1Text;
            SecondStepText = Category2Text;
            ThirdStepText = Category3Text;

            // Set the correct button keys for each category
            CorrectButtonKeyCategory1 = OptionAButton.viewDataKey;
            CorrectButtonKeyCategory2 = OptionBButton.viewDataKey;
            CorrectButtonKeyCategory3 = OptionCButton.viewDataKey;

            OptionATextCategory1 = Cat0ButtonAText;
            OptionBTextCategory1 = Cat0ButtonBText;
            OptionCTextCategory1 = Cat0ButtonCText;

            OptionATextCategory2 = Cat1ButtonAText;
            OptionBTextCategory2 = Cat1ButtonBText;
            OptionCTextCategory2 = Cat1ButtonCText;

            OptionATextCategory3 = Cat2ButtonAText;
            OptionBTextCategory3 = Cat2ButtonBText;
            OptionCTextCategory3 = Cat2ButtonCText;
        }

        protected override void ConfigureToastInfoMap()
        {
            // Category 1 - Add empty toast for correct answer (A)
            ToastInfoMap[OptionAButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = string.Empty
            });

            // Category 1 incorrect answers
            ToastInfoMap[OptionBButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = Feedback
            });
            ToastInfoMap[OptionCButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = Feedback
            });

            // Category 2 - Add empty toast for correct answer (B)
            ToastInfoMap[OptionBButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = string.Empty
            });

            // Category 2 incorrect answers
            ToastInfoMap[OptionAButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = Feedback
            });
            ToastInfoMap[OptionCButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = Feedback
            });

            // Category 3 - Add empty toast for correct answer (C)
            ToastInfoMap[OptionCButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = string.Empty
            });

            // Category 3 incorrect answers
            ToastInfoMap[OptionAButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = Feedback
            });
            ToastInfoMap[OptionBButton.viewDataKey].Add(new ToastInformation
            {
                ToastTimeout = ToastTimeout,
                ToastFeedback = Feedback
            });
        }

        public void SetCircuitTestingQuizCompletedStatus(bool status)
        {
            isCircuitTestingQuizCompleted = status;
            cloudSaveAdapter.Save();
        }

        public void OnLoadComplete()
        {
            if (isCircuitTestingQuizCompleted)
            {
                QuizFinished?.Invoke();
                DisplayAfterQuizFinished?.Invoke();
            }
        }
    }
}