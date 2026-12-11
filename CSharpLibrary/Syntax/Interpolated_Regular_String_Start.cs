//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule Interpolated-Regular-String-Start
	//

	[DataContract]
	public class	Interpolated_Regular_String_Start : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Interpolated-Regular-String-Start
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Interpolated-Regular-String-Start
		{
			g_Interpolated_Regular_String_Start_1 = 1,	// '$"'

		};
		#endregion
		#region production markers associated with the syntax rule Interpolated-Regular-String-Start

		// markers associated with production: Interpolated-Regular-String-Start -> '$"'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Interpolated-Regular-String-Start

		// Constructor declaration(s) associated with production(s) of syntax rule Interpolated-Regular-String-Start

		//
		// Constructor associated with the following production(s)
		// Interpolated-Regular-String-Start -> '$"'

		//

		public Interpolated_Regular_String_Start (SyntaxTreeToken p_token) : base ((uint) ProductionID._Interpolated_Regular_String_Start_ID, (uint) production_kind.g_Interpolated_Regular_String_Start_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_irss = p_token;
		}

		public Interpolated_Regular_String_Start () { }

		// Copy constructor

		public Interpolated_Regular_String_Start (Interpolated_Regular_String_Start p_Interpolated_Regular_String_Start) : base (p_Interpolated_Regular_String_Start.id, p_Interpolated_Regular_String_Start.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Interpolated_Regular_String_Start.appInfo;
			switch ((production_kind) p_Interpolated_Regular_String_Start.kind)
			{
				case production_kind.g_Interpolated_Regular_String_Start_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_irss = (p_Interpolated_Regular_String_Start.m_irss != null) ? new SyntaxTreeToken (p_Interpolated_Regular_String_Start.m_irss) : null) != null) m_irss.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Interpolated_Regular_String_Start" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Interpolated_Regular_String_Start (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_irss?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Interpolated-Regular-String-Start

		// Content changing function(s) associated with production(s) of syntax rule Interpolated-Regular-String-Start

		//
		// Content changing function associated with following production(s)
		// Interpolated-Regular-String-Start -> '$"'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Regular_String_Start_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_irss = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Interpolated-Regular-String-Start
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_irss != null) && m_irss.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Interpolated-Regular-String-Start

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Regular-String-Start
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Interpolated_Regular_String_Start_1:
					// emit syntax tree node associated with production
					// Interpolated-Regular-String-Start: '$"'

					s += m_irss.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Regular-String-Start
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Interpolated_Regular_String_Start (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Interpolated_Regular_String_Start_1:
					// emit syntax tree node associated with production
					// Interpolated-Regular-String-Start: '$"'

					s += "irss";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Interpolated-Regular-String-Start

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Regular-String-Start with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Interpolated_Regular_String_Start.production_kind kind = (Interpolated_Regular_String_Start.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Interpolated_Regular_String_Start.production_kind.g_Interpolated_Regular_String_Start_1:
					// traverse syntax tree node associated with production
					// Interpolated-Regular-String-Start: '$"'

						m_irss.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_irss?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Interpolated-Regular-String-Start
		//

		public void _init ()
		{
			m_irss = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Interpolated-Regular-String-Start

		// counter of all nodes associated with syntax rule Interpolated-Regular-String-Start
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Interpolated-Regular-String-Start
		[DataMember (Name = "m_irss")] public SyntaxTreeToken m_irss { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Interpolated-Regular-String-Start

		// delegate function (callback) prototype associated with syntax rule Interpolated-Regular-String-Start
		public delegate bool Interpolated_Regular_String_Start_Callback (SyntaxTreeCallbackReason reason, Interpolated_Regular_String_Start.production_kind kind, Interpolated_Regular_String_Start p_Interpolated_Regular_String_Start);

		// event associated with syntax rule Interpolated-Regular-String-Start
		public event Interpolated_Regular_String_Start_Callback Interpolated_Regular_String_Start_Event;

		// event trigger associated with syntax rule Interpolated-Regular-String-Start
		public bool Raise_Interpolated_Regular_String_Start_Event (SyntaxTreeCallbackReason reason, Interpolated_Regular_String_Start.production_kind kind, Interpolated_Regular_String_Start p_Interpolated_Regular_String_Start)
		{
			bool? status = Interpolated_Regular_String_Start_Event?.Invoke (reason, kind, p_Interpolated_Regular_String_Start);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Interpolated-Regular-String-Start
		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Regular-String-Start
		//

		public void Traverse (Interpolated_Regular_String_Start p_Interpolated_Regular_String_Start)
		{
			if (p_Interpolated_Regular_String_Start.isLocked())
				return;
			p_Interpolated_Regular_String_Start.dolock();
			Interpolated_Regular_String_Start.production_kind kind = (Interpolated_Regular_String_Start.production_kind) p_Interpolated_Regular_String_Start.kind;
			p_Interpolated_Regular_String_Start.turn_reset ();
			if (Raise_Interpolated_Regular_String_Start_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Interpolated_Regular_String_Start))
			switch (kind)
			{
				case Interpolated_Regular_String_Start.production_kind.g_Interpolated_Regular_String_Start_1:
					// traverse syntax tree node associated with production
					// Interpolated-Regular-String-Start: '$"'

				break;
			}
			Raise_Interpolated_Regular_String_Start_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Interpolated_Regular_String_Start);
			p_Interpolated_Regular_String_Start.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Regular-String-Start
		//

		public void TraverseCommon (Interpolated_Regular_String_Start p_Interpolated_Regular_String_Start)
		{
			Interpolated_Regular_String_Start.production_kind kind = (Interpolated_Regular_String_Start.production_kind) p_Interpolated_Regular_String_Start.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Interpolated_Regular_String_Start))
			switch (kind)
			{
				case Interpolated_Regular_String_Start.production_kind.g_Interpolated_Regular_String_Start_1:
					// traverse syntax tree node associated with production
					// Interpolated-Regular-String-Start: '$"'

						TraverseCommon (p_Interpolated_Regular_String_Start.m_irss);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Interpolated_Regular_String_Start);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Interpolated-Regular-String-Start

		//
		// create syntax tree node associated with production
		// Interpolated-Regular-String-Start: '$"'

		//

		public Interpolated_Regular_String_Start Interpolated_Regular_String_Start_1 (SyntaxTreeToken p_token)
		{
			Interpolated_Regular_String_Start p_Interpolated_Regular_String_Start_ref = new Interpolated_Regular_String_Start(p_token);
			p_token.parent = p_Interpolated_Regular_String_Start_ref;
			Raise_Interpolated_Regular_String_Start_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Regular_String_Start.production_kind.g_Interpolated_Regular_String_Start_1, p_Interpolated_Regular_String_Start_ref);
			return p_Interpolated_Regular_String_Start_ref;
		}
		#endregion
	};
}
