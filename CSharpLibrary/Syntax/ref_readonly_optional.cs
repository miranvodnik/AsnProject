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
	// class associated with syntax rule ref-readonly-optional
	//

	[DataContract]
	public class	ref_readonly_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule ref-readonly-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule ref-readonly-optional
		{
			g_ref_readonly_optional_1 = 1,	// %empty

			g_ref_readonly_optional_2 = 2,	// ref-readonly

		};
		#endregion
		#region production markers associated with the syntax rule ref-readonly-optional

		// markers associated with production: ref-readonly-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: ref-readonly-optional -> ref-readonly

		public enum production_marker_2 : ushort
		{
			m_ref_readonly,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule ref-readonly-optional

		// Constructor declaration(s) associated with production(s) of syntax rule ref-readonly-optional

		//
		// Constructor associated with the following production(s)
		// ref-readonly-optional -> %empty

		//

		public ref_readonly_optional () : base ((uint) ProductionID._ref_readonly_optional_ID, (uint) production_kind.g_ref_readonly_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// ref-readonly-optional -> ref-readonly

		//

		public ref_readonly_optional (ref_readonly p_ref_readonly) : base ((uint) ProductionID._ref_readonly_optional_ID, (uint) production_kind.g_ref_readonly_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_ref_readonly = p_ref_readonly;
		}

		// Copy constructor

		public ref_readonly_optional (ref_readonly_optional p_ref_readonly_optional) : base (p_ref_readonly_optional.id, p_ref_readonly_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_ref_readonly_optional.appInfo;
			switch ((production_kind) p_ref_readonly_optional.kind)
			{
				case production_kind.g_ref_readonly_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_ref_readonly_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ref_readonly = (p_ref_readonly_optional.m_ref_readonly != null) ? new ref_readonly (p_ref_readonly_optional.m_ref_readonly) : null) != null) m_ref_readonly.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "ref_readonly_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new ref_readonly_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ref_readonly?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule ref-readonly-optional

		// Content changing function(s) associated with production(s) of syntax rule ref-readonly-optional

		//
		// Content changing function associated with following production(s)
		// ref-readonly-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_ref_readonly_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// ref-readonly-optional -> ref-readonly

		//

		public void change(ref_readonly p_ref_readonly)
		{
			_init ();
			this.kind = (uint) production_kind.g_ref_readonly_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_ref_readonly = p_ref_readonly;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule ref-readonly-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ref_readonly != null) && m_ref_readonly.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule ref-readonly-optional

		//
		// emit production tree node associated with any production of syntax rule ref-readonly-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_ref_readonly_optional_1:
					// emit syntax tree node associated with production
					// ref-readonly-optional: %empty

				break;
				case production_kind.g_ref_readonly_optional_2:
					// emit syntax tree node associated with production
					// ref-readonly-optional: ref-readonly

					s += m_ref_readonly.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule ref-readonly-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "ref_readonly_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_ref_readonly_optional_1:
					// emit syntax tree node associated with production
					// ref-readonly-optional: %empty

				break;
				case production_kind.g_ref_readonly_optional_2:
					// emit syntax tree node associated with production
					// ref-readonly-optional: ref-readonly

					s += m_ref_readonly.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule ref-readonly-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule ref-readonly-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			ref_readonly_optional.production_kind kind = (ref_readonly_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case ref_readonly_optional.production_kind.g_ref_readonly_optional_1:
					// traverse syntax tree node associated with production
					// ref-readonly-optional: %empty

				break;
				case ref_readonly_optional.production_kind.g_ref_readonly_optional_2:
					// traverse syntax tree node associated with production
					// ref-readonly-optional: ref-readonly

						m_ref_readonly.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ref_readonly?.reparent (this);
		}

		//
		// initialize object associated with syntax rule ref-readonly-optional
		//

		public void _init ()
		{
			m_ref_readonly = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule ref-readonly-optional

		// counter of all nodes associated with syntax rule ref-readonly-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule ref-readonly-optional
		[DataMember (Name = "m_ref_readonly")] public ref_readonly m_ref_readonly { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule ref-readonly-optional

		// delegate function (callback) prototype associated with syntax rule ref-readonly-optional
		public delegate bool ref_readonly_optional_Callback (SyntaxTreeCallbackReason reason, ref_readonly_optional.production_kind kind, ref_readonly_optional p_ref_readonly_optional);

		// event associated with syntax rule ref-readonly-optional
		public event ref_readonly_optional_Callback ref_readonly_optional_Event;

		// event trigger associated with syntax rule ref-readonly-optional
		public bool Raise_ref_readonly_optional_Event (SyntaxTreeCallbackReason reason, ref_readonly_optional.production_kind kind, ref_readonly_optional p_ref_readonly_optional)
		{
			bool? status = ref_readonly_optional_Event?.Invoke (reason, kind, p_ref_readonly_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule ref-readonly-optional
		//
		// traverse syntax tree node associated with any production of syntax rule ref-readonly-optional
		//

		public void Traverse (ref_readonly_optional p_ref_readonly_optional)
		{
			if (p_ref_readonly_optional.isLocked())
				return;
			p_ref_readonly_optional.dolock();
			ref_readonly_optional.production_kind kind = (ref_readonly_optional.production_kind) p_ref_readonly_optional.kind;
			p_ref_readonly_optional.turn_reset ();
			if (Raise_ref_readonly_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_ref_readonly_optional))
			switch (kind)
			{
				case ref_readonly_optional.production_kind.g_ref_readonly_optional_1:
					// traverse syntax tree node associated with production
					// ref-readonly-optional: %empty

				break;
				case ref_readonly_optional.production_kind.g_ref_readonly_optional_2:
					// traverse syntax tree node associated with production
					// ref-readonly-optional: ref-readonly

					if (Raise_ref_readonly_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ref_readonly_optional))
						Traverse (p_ref_readonly_optional.m_ref_readonly);
					p_ref_readonly_optional.turn_inc ();
					Raise_ref_readonly_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ref_readonly_optional);
				break;
			}
			Raise_ref_readonly_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_ref_readonly_optional);
			p_ref_readonly_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule ref-readonly-optional
		//

		public void TraverseCommon (ref_readonly_optional p_ref_readonly_optional)
		{
			ref_readonly_optional.production_kind kind = (ref_readonly_optional.production_kind) p_ref_readonly_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_ref_readonly_optional))
			switch (kind)
			{
				case ref_readonly_optional.production_kind.g_ref_readonly_optional_1:
					// traverse syntax tree node associated with production
					// ref-readonly-optional: %empty

				break;
				case ref_readonly_optional.production_kind.g_ref_readonly_optional_2:
					// traverse syntax tree node associated with production
					// ref-readonly-optional: ref-readonly

						TraverseCommon (p_ref_readonly_optional.m_ref_readonly);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_ref_readonly_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule ref-readonly-optional

		//
		// create syntax tree node associated with production
		// ref-readonly-optional: %empty

		//

		public ref_readonly_optional ref_readonly_optional_1 ()
		{
			ref_readonly_optional p_ref_readonly_optional_ref = new ref_readonly_optional();
			Raise_ref_readonly_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ref_readonly_optional.production_kind.g_ref_readonly_optional_1, p_ref_readonly_optional_ref);
			return p_ref_readonly_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// ref-readonly-optional: ref-readonly

		//

		public ref_readonly_optional ref_readonly_optional_2 (ref_readonly p_ref_readonly)
		{
			ref_readonly_optional p_ref_readonly_optional_ref = new ref_readonly_optional(p_ref_readonly);
			p_ref_readonly.parent = p_ref_readonly_optional_ref;
			Raise_ref_readonly_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ref_readonly_optional.production_kind.g_ref_readonly_optional_2, p_ref_readonly_optional_ref);
			return p_ref_readonly_optional_ref;
		}
		#endregion
	};
}
