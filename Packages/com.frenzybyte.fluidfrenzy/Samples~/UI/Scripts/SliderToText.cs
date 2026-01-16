using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FluidFrenzy.Samples
{
	public class SliderToText : MonoBehaviour
	{

		public Text sliderText;
		public Slider slider;

		private void Awake()
		{
			if (slider && sliderText)
			{
				slider.onValueChanged.Invoke(slider.value);
			}
		}

		public void OnValueChanged()
		{
			if (slider && sliderText)
			{
				sliderText.text = slider.value.ToString("0");
			}
		}
	}
}