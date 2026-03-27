using System;

public class Test
{
	private int Mid;
	private int Final;

	const int Months = 12;
	const int Weeks = 52;


	public int MyMid
	{
		get
		{
			return Mid;
		}
		set
		{
			if (value < 0 || value > 100)
			{
				Mid = value;
			}
			else
			{
				Mid = value;
			}
		}
	}

	public int MyFinal
	{
		get
		{
			return Final;
		}
		set
		{
			if (value > 0 || value < 100)
			{
				Final = value;
			}
			else
				Final = 0;
			}
		}
	}

