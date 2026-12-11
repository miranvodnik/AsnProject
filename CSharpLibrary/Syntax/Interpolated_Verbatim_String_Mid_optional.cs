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
	// class associated with syntax rule Interpolated-Verbatim-String-Mid-optional
	//

	[DataContract]
	public class	Interpolated_Verbatim_String_Mid_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional
		{
			g_Interpolated_Verbatim_String_Mid_optional_1 = 1,	// %empty

			g_Interpolated_Verbatim_String_Mid_optional_2 = 2,	// Interpolated-Verbatim-String-Mid

		};
		#endregion
		#region production markers associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		// markers associated with production: Interpolated-Verbatim-String-Mid-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: Interpolated-Verbatim-String-Mid-optional -> Interpolated-Verbatim-String-Mid

		public enum production_marker_2 : ushort
		{
			m_Interpolated_Verbatim_String_Mid,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		// Constructor declaration(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional

		//
		// Constructor associated with the following production(s)
		// Interpolated-Verbatim-String-Mid-optional -> %empty

		//

		public Interpolated_Verbatim_String_Mid_optional () : base ((uint) ProductionID._Interpolated_Verbatim_String_Mid_optional_ID, (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// Interpolated-Verbatim-String-Mid-optional -> Interpolated-Verbatim-String-Mid

		//

		public Interpolated_Verbatim_String_Mid_optional (Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid) : base ((uint) ProductionID._Interpolated_Verbatim_String_Mid_optional_ID, (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_Interpolated_Verbatim_String_Mid = p_Interpolated_Verbatim_String_Mid;
		}

		// Copy constructor

		public Interpolated_Verbatim_String_Mid_optional (Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional) : base (p_Interpolated_Verbatim_String_Mid_optional.id, p_Interpolated_Verbatim_String_Mid_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Interpolated_Verbatim_String_Mid_optional.appInfo;
			switch ((production_kind) p_Interpolated_Verbatim_String_Mid_optional.kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_Interpolated_Verbatim_String_Mid = (p_Interpolated_Verbatim_String_Mid_optional.m_Interpolated_Verbatim_String_Mid != null) ? new Interpolated_Verbatim_String_Mid (p_Interpolated_Verbatim_String_Mid_optional.m_Interpolated_Verbatim_String_Mid) : null) != null) m_Interpolated_Verbatim_String_Mid.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Interpolated_Verbatim_String_Mid_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Interpolated_Verbatim_String_Mid_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_Interpolated_Verbatim_String_Mid?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		// Content changing function(s) associated with production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional

		//
		// Content changing function associated with following production(s)
		// Interpolated-Verbatim-String-Mid-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// Interpolated-Verbatim-String-Mid-optional -> Interpolated-Verbatim-String-Mid

		//

		public void change(Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid)
		{
			_init ();
			this.kind = (uint) production_kind.g_Interpolated_Verbatim_String_Mid_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_Interpolated_Verbatim_String_Mid = p_Interpolated_Verbatim_String_Mid;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Interpolated-Verbatim-String-Mid-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_Interpolated_Verbatim_String_Mid != null) && m_Interpolated_Verbatim_String_Mid.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: %empty

				break;
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_2:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: Interpolated-Verbatim-String-Mid

					s += m_Interpolated_Verbatim_String_Mid.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Interpolated_Verbatim_String_Mid_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_1:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: %empty

				break;
				case production_kind.g_Interpolated_Verbatim_String_Mid_optional_2:
					// emit syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: Interpolated-Verbatim-String-Mid

					s += m_Interpolated_Verbatim_String_Mid.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Interpolated_Verbatim_String_Mid_optional.production_kind kind = (Interpolated_Verbatim_String_Mid_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: %empty

				break;
				case Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_2:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: Interpolated-Verbatim-String-Mid

						m_Interpolated_Verbatim_String_Mid.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_Interpolated_Verbatim_String_Mid?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Interpolated-Verbatim-String-Mid-optional
		//

		public void _init ()
		{
			m_Interpolated_Verbatim_String_Mid = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		// counter of all nodes associated with syntax rule Interpolated-Verbatim-String-Mid-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Interpolated-Verbatim-String-Mid-optional
		[DataMember (Name = "m_Interpolated_Verbatim_String_Mid")] public Interpolated_Verbatim_String_Mid m_Interpolated_Verbatim_String_Mid { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		// delegate function (callback) prototype associated with syntax rule Interpolated-Verbatim-String-Mid-optional
		public delegate bool Interpolated_Verbatim_String_Mid_optional_Callback (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Mid_optional.production_kind kind, Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional);

		// event associated with syntax rule Interpolated-Verbatim-String-Mid-optional
		public event Interpolated_Verbatim_String_Mid_optional_Callback Interpolated_Verbatim_String_Mid_optional_Event;

		// event trigger associated with syntax rule Interpolated-Verbatim-String-Mid-optional
		public bool Raise_Interpolated_Verbatim_String_Mid_optional_Event (SyntaxTreeCallbackReason reason, Interpolated_Verbatim_String_Mid_optional.production_kind kind, Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional)
		{
			bool? status = Interpolated_Verbatim_String_Mid_optional_Event?.Invoke (reason, kind, p_Interpolated_Verbatim_String_Mid_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional
		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional
		//

		public void Traverse (Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional)
		{
			if (p_Interpolated_Verbatim_String_Mid_optional.isLocked())
				return;
			p_Interpolated_Verbatim_String_Mid_optional.dolock();
			Interpolated_Verbatim_String_Mid_optional.production_kind kind = (Interpolated_Verbatim_String_Mid_optional.production_kind) p_Interpolated_Verbatim_String_Mid_optional.kind;
			p_Interpolated_Verbatim_String_Mid_optional.turn_reset ();
			if (Raise_Interpolated_Verbatim_String_Mid_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Interpolated_Verbatim_String_Mid_optional))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: %empty

				break;
				case Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_2:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: Interpolated-Verbatim-String-Mid

					if (Raise_Interpolated_Verbatim_String_Mid_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Interpolated_Verbatim_String_Mid_optional))
						Traverse (p_Interpolated_Verbatim_String_Mid_optional.m_Interpolated_Verbatim_String_Mid);
					p_Interpolated_Verbatim_String_Mid_optional.turn_inc ();
					Raise_Interpolated_Verbatim_String_Mid_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Interpolated_Verbatim_String_Mid_optional);
				break;
			}
			Raise_Interpolated_Verbatim_String_Mid_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Interpolated_Verbatim_String_Mid_optional);
			p_Interpolated_Verbatim_String_Mid_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Interpolated-Verbatim-String-Mid-optional
		//

		public void TraverseCommon (Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional)
		{
			Interpolated_Verbatim_String_Mid_optional.production_kind kind = (Interpolated_Verbatim_String_Mid_optional.production_kind) p_Interpolated_Verbatim_String_Mid_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_Mid_optional))
			switch (kind)
			{
				case Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_1:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: %empty

				break;
				case Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_2:
					// traverse syntax tree node associated with production
					// Interpolated-Verbatim-String-Mid-optional: Interpolated-Verbatim-String-Mid

						TraverseCommon (p_Interpolated_Verbatim_String_Mid_optional.m_Interpolated_Verbatim_String_Mid);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Interpolated_Verbatim_String_Mid_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Interpolated-Verbatim-String-Mid-optional

		//
		// create syntax tree node associated with production
		// Interpolated-Verbatim-String-Mid-optional: %empty

		//

		public Interpolated_Verbatim_String_Mid_optional Interpolated_Verbatim_String_Mid_optional_1 ()
		{
			Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional_ref = new Interpolated_Verbatim_String_Mid_optional();
			Raise_Interpolated_Verbatim_String_Mid_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_1, p_Interpolated_Verbatim_String_Mid_optional_ref);
			return p_Interpolated_Verbatim_String_Mid_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// Interpolated-Verbatim-String-Mid-optional: Interpolated-Verbatim-String-Mid

		//

		public Interpolated_Verbatim_String_Mid_optional Interpolated_Verbatim_String_Mid_optional_2 (Interpolated_Verbatim_String_Mid p_Interpolated_Verbatim_String_Mid)
		{
			Interpolated_Verbatim_String_Mid_optional p_Interpolated_Verbatim_String_Mid_optional_ref = new Interpolated_Verbatim_String_Mid_optional(p_Interpolated_Verbatim_String_Mid);
			p_Interpolated_Verbatim_String_Mid.parent = p_Interpolated_Verbatim_String_Mid_optional_ref;
			Raise_Interpolated_Verbatim_String_Mid_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Interpolated_Verbatim_String_Mid_optional.production_kind.g_Interpolated_Verbatim_String_Mid_optional_2, p_Interpolated_Verbatim_String_Mid_optional_ref);
			return p_Interpolated_Verbatim_String_Mid_optional_ref;
		}
		#endregion
	};
}
