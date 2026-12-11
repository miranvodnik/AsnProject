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
	// class associated with syntax rule case-guard-optional
	//

	[DataContract]
	public class	case_guard_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule case-guard-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule case-guard-optional
		{
			g_case_guard_optional_1 = 1,	// %empty

			g_case_guard_optional_2 = 2,	// case-guard

		};
		#endregion
		#region production markers associated with the syntax rule case-guard-optional

		// markers associated with production: case-guard-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: case-guard-optional -> case-guard

		public enum production_marker_2 : ushort
		{
			m_case_guard,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule case-guard-optional

		// Constructor declaration(s) associated with production(s) of syntax rule case-guard-optional

		//
		// Constructor associated with the following production(s)
		// case-guard-optional -> %empty

		//

		public case_guard_optional () : base ((uint) ProductionID._case_guard_optional_ID, (uint) production_kind.g_case_guard_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// case-guard-optional -> case-guard

		//

		public case_guard_optional (case_guard p_case_guard) : base ((uint) ProductionID._case_guard_optional_ID, (uint) production_kind.g_case_guard_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_case_guard = p_case_guard;
		}

		// Copy constructor

		public case_guard_optional (case_guard_optional p_case_guard_optional) : base (p_case_guard_optional.id, p_case_guard_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_case_guard_optional.appInfo;
			switch ((production_kind) p_case_guard_optional.kind)
			{
				case production_kind.g_case_guard_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_case_guard_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_case_guard = (p_case_guard_optional.m_case_guard != null) ? new case_guard (p_case_guard_optional.m_case_guard) : null) != null) m_case_guard.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "case_guard_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new case_guard_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_case_guard?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule case-guard-optional

		// Content changing function(s) associated with production(s) of syntax rule case-guard-optional

		//
		// Content changing function associated with following production(s)
		// case-guard-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_case_guard_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// case-guard-optional -> case-guard

		//

		public void change(case_guard p_case_guard)
		{
			_init ();
			this.kind = (uint) production_kind.g_case_guard_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_case_guard = p_case_guard;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule case-guard-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_case_guard != null) && m_case_guard.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule case-guard-optional

		//
		// emit production tree node associated with any production of syntax rule case-guard-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_case_guard_optional_1:
					// emit syntax tree node associated with production
					// case-guard-optional: %empty

				break;
				case production_kind.g_case_guard_optional_2:
					// emit syntax tree node associated with production
					// case-guard-optional: case-guard

					s += m_case_guard.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule case-guard-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "case_guard_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_case_guard_optional_1:
					// emit syntax tree node associated with production
					// case-guard-optional: %empty

				break;
				case production_kind.g_case_guard_optional_2:
					// emit syntax tree node associated with production
					// case-guard-optional: case-guard

					s += m_case_guard.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule case-guard-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule case-guard-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			case_guard_optional.production_kind kind = (case_guard_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case case_guard_optional.production_kind.g_case_guard_optional_1:
					// traverse syntax tree node associated with production
					// case-guard-optional: %empty

				break;
				case case_guard_optional.production_kind.g_case_guard_optional_2:
					// traverse syntax tree node associated with production
					// case-guard-optional: case-guard

						m_case_guard.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_case_guard?.reparent (this);
		}

		//
		// initialize object associated with syntax rule case-guard-optional
		//

		public void _init ()
		{
			m_case_guard = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule case-guard-optional

		// counter of all nodes associated with syntax rule case-guard-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule case-guard-optional
		[DataMember (Name = "m_case_guard")] public case_guard m_case_guard { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule case-guard-optional

		// delegate function (callback) prototype associated with syntax rule case-guard-optional
		public delegate bool case_guard_optional_Callback (SyntaxTreeCallbackReason reason, case_guard_optional.production_kind kind, case_guard_optional p_case_guard_optional);

		// event associated with syntax rule case-guard-optional
		public event case_guard_optional_Callback case_guard_optional_Event;

		// event trigger associated with syntax rule case-guard-optional
		public bool Raise_case_guard_optional_Event (SyntaxTreeCallbackReason reason, case_guard_optional.production_kind kind, case_guard_optional p_case_guard_optional)
		{
			bool? status = case_guard_optional_Event?.Invoke (reason, kind, p_case_guard_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule case-guard-optional
		//
		// traverse syntax tree node associated with any production of syntax rule case-guard-optional
		//

		public void Traverse (case_guard_optional p_case_guard_optional)
		{
			if (p_case_guard_optional.isLocked())
				return;
			p_case_guard_optional.dolock();
			case_guard_optional.production_kind kind = (case_guard_optional.production_kind) p_case_guard_optional.kind;
			p_case_guard_optional.turn_reset ();
			if (Raise_case_guard_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_case_guard_optional))
			switch (kind)
			{
				case case_guard_optional.production_kind.g_case_guard_optional_1:
					// traverse syntax tree node associated with production
					// case-guard-optional: %empty

				break;
				case case_guard_optional.production_kind.g_case_guard_optional_2:
					// traverse syntax tree node associated with production
					// case-guard-optional: case-guard

					if (Raise_case_guard_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_case_guard_optional))
						Traverse (p_case_guard_optional.m_case_guard);
					p_case_guard_optional.turn_inc ();
					Raise_case_guard_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_case_guard_optional);
				break;
			}
			Raise_case_guard_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_case_guard_optional);
			p_case_guard_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule case-guard-optional
		//

		public void TraverseCommon (case_guard_optional p_case_guard_optional)
		{
			case_guard_optional.production_kind kind = (case_guard_optional.production_kind) p_case_guard_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_case_guard_optional))
			switch (kind)
			{
				case case_guard_optional.production_kind.g_case_guard_optional_1:
					// traverse syntax tree node associated with production
					// case-guard-optional: %empty

				break;
				case case_guard_optional.production_kind.g_case_guard_optional_2:
					// traverse syntax tree node associated with production
					// case-guard-optional: case-guard

						TraverseCommon (p_case_guard_optional.m_case_guard);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_case_guard_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule case-guard-optional

		//
		// create syntax tree node associated with production
		// case-guard-optional: %empty

		//

		public case_guard_optional case_guard_optional_1 ()
		{
			case_guard_optional p_case_guard_optional_ref = new case_guard_optional();
			Raise_case_guard_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, case_guard_optional.production_kind.g_case_guard_optional_1, p_case_guard_optional_ref);
			return p_case_guard_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// case-guard-optional: case-guard

		//

		public case_guard_optional case_guard_optional_2 (case_guard p_case_guard)
		{
			case_guard_optional p_case_guard_optional_ref = new case_guard_optional(p_case_guard);
			p_case_guard.parent = p_case_guard_optional_ref;
			Raise_case_guard_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, case_guard_optional.production_kind.g_case_guard_optional_2, p_case_guard_optional_ref);
			return p_case_guard_optional_ref;
		}
		#endregion
	};
}
