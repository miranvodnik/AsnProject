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
	// class associated with syntax rule Interpolated-Verbatim-String-Start
	//

	[DataContract]
	public class	Interpolated_Verbatim_String_Start : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Interpolated-Verbatim-String-Start
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Interpolated-Verbatim-String-Start
		{
			g_Interpolated_Verbatim_String_Start_1 = 1,	// '$@"'

		};
		#endregion
		#region production markers associated with the syntax rule Interpolated-Verbatim-String-Start

		// markers associated with production: Interpolated-Verbatim-String-Start -> '$@"'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Interpolated-Verbatim-String-Start

		// Constructor declaration(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Start

		//
		// Constructor associated with the following production(s)
		// Interpolated-Verbatim-String-Start -> '$@"'

		//

		public Interpolated_Verbatim_String_Start (SyntaxTreeToken p_token) : base ((uint) ProductionID._Interpolated_Verbatim_String_Start_ID, (uint) production_kind.g_Interpolated_Verbatim_String_Start_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_ivss = p_token;
		}

		public Interpolated_Verbatim_String_Start () { }

		// Copy constructor

		public Interpolated_Verbatim_String_Start (Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start) : base (p_Interpolated_Verbatim_String_Start.id, p_Interpolated_Verbatim_String_Start.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Interpolated_Verbatim_String_Start.appInfo;
			switch ((production_kind) p_Interpolated_Verbatim_String_Start.kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_Start_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ivss = (p_Interpolated_Verbatim_String_Start.m_ivss != null) ? new SyntaxTreeToken (p_Interpolated_Verbatim_String_Start.m_ivss) : null) != null) m_ivss.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Interpolated_Verbatim_String_Start" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Interpolated_Verbatim_String_Start (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ivss?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Interpolated-Verbatim-String-Start

		// Content changing function(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Start

		//
		// Content changing function associated with following production(s)
		// Interpolated-Verbatim-String-Start -> '$@"'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Verbatim_String_Start_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_ivss = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Interpolated-Verbatim-String-Start
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ivss != null) && m_ivss.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Interpolated-Verbatim-String-Start

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Start
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_Start_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Start: '$@"'

					s += m_ivss.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Start
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Interpolated_Verbatim_String_Start (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Interpolated_Verbatim_String_Start_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Start: '$@"'

					s += "ivss";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Interpolated-Verbatim-String-Start

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Start with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Interpolated_Verbatim_String_Start.production_kind kind = (Interpolated_Verbatim_String_Start.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Start.production_kind.g_Interpolated_Verbatim_String_Start_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Start: '$@"'

						m_ivss.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ivss?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Interpolated-Verbatim-String-Start
		//

		public void _init ()
		{
			m_ivss = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Interpolated-Verbatim-String-Start

		// counter of all nodes associated with syntax rule Interpolated-Verbatim-String-Start
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Interpolated-Verbatim-String-Start
		[DataMember (Name = "m_ivss")] public SyntaxTreeToken m_ivss { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Interpolated-Verbatim-String-Start

		// delegate function (callback) prototype associated with syntax rule Interpolated-Verbatim-String-Start
		public delegate bool Interpolated_Verbatim_String_Start_Callback (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Start.production_kind kind, Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start);

		// event associated with syntax rule Interpolated-Verbatim-String-Start
		public event Interpolated_Verbatim_String_Start_Callback Interpolated_Verbatim_String_Start_Event;

		// event trigger associated with syntax rule Interpolated-Verbatim-String-Start
		public bool Raise_Interpolated_Verbatim_String_Start_Event (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Start.production_kind kind, Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start)
		{
			bool? status = Interpolated_Verbatim_String_Start_Event?.Invoke (reason, kind, p_Interpolated_Verbatim_String_Start);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Interpolated-Verbatim-String-Start
		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Start
		//

		public void Traverse (Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start)
		{
			if (p_Interpolated_Verbatim_String_Start.isLocked())
				return;
			p_Interpolated_Verbatim_String_Start.dolock();
			Interpolated_Verbatim_String_Start.production_kind kind = (Interpolated_Verbatim_String_Start.production_kind) p_Interpolated_Verbatim_String_Start.kind;
			p_Interpolated_Verbatim_String_Start.turn_reset ();
			if (Raise_Interpolated_Verbatim_String_Start_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Interpolated_Verbatim_String_Start))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Start.production_kind.g_Interpolated_Verbatim_String_Start_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Start: '$@"'

				break;
			}
			Raise_Interpolated_Verbatim_String_Start_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Interpolated_Verbatim_String_Start);
			p_Interpolated_Verbatim_String_Start.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Start
		//

		public void TraverseCommon (Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start)
		{
			Interpolated_Verbatim_String_Start.production_kind kind = (Interpolated_Verbatim_String_Start.production_kind) p_Interpolated_Verbatim_String_Start.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_Start))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Start.production_kind.g_Interpolated_Verbatim_String_Start_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Start: '$@"'

						TraverseCommon (p_Interpolated_Verbatim_String_Start.m_ivss);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_Start);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Interpolated-Verbatim-String-Start

		//
		// create syntax tree node associated with production
		// Interpolated-Verbatim-String-Start: '$@"'

		//

		public Interpolated_Verbatim_String_Start Interpolated_Verbatim_String_Start_1 (SyntaxTreeToken p_token)
		{
			Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start_ref = new Interpolated_Verbatim_String_Start(p_token);
			p_token.parent = p_Interpolated_Verbatim_String_Start_ref;
			Raise_Interpolated_Verbatim_String_Start_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Verbatim_String_Start.production_kind.g_Interpolated_Verbatim_String_Start_1, p_Interpolated_Verbatim_String_Start_ref);
			return p_Interpolated_Verbatim_String_Start_ref;
		}
		#endregion
	};
}
