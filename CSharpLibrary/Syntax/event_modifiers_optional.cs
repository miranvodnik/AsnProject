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
	// class associated with syntax rule event-modifiers-optional
	//

	[DataContract]
	public class	event_modifiers_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule event-modifiers-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule event-modifiers-optional
		{
			g_event_modifiers_optional_1 = 1,	// %empty

			g_event_modifiers_optional_2 = 2,	// event-modifiers

		};
		#endregion
		#region production markers associated with the syntax rule event-modifiers-optional

		// markers associated with production: event-modifiers-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: event-modifiers-optional -> event-modifiers

		public enum production_marker_2 : ushort
		{
			m_event_modifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule event-modifiers-optional

		// Constructor declaration(s) associated with production(s) of syntax rule event-modifiers-optional

		//
		// Constructor associated with the following production(s)
		// event-modifiers-optional -> %empty

		//

		public event_modifiers_optional () : base ((uint) ProductionID._event_modifiers_optional_ID, (uint) production_kind.g_event_modifiers_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// event-modifiers-optional -> event-modifiers

		//

		public event_modifiers_optional (event_modifiers p_event_modifiers) : base ((uint) ProductionID._event_modifiers_optional_ID, (uint) production_kind.g_event_modifiers_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_event_modifiers = p_event_modifiers;
		}

		// Copy constructor

		public event_modifiers_optional (event_modifiers_optional p_event_modifiers_optional) : base (p_event_modifiers_optional.id, p_event_modifiers_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_event_modifiers_optional.appInfo;
			switch ((production_kind) p_event_modifiers_optional.kind)
			{
				case production_kind.g_event_modifiers_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_event_modifiers_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_event_modifiers = (p_event_modifiers_optional.m_event_modifiers != null) ? new event_modifiers (p_event_modifiers_optional.m_event_modifiers) : null) != null) m_event_modifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "event_modifiers_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new event_modifiers_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_event_modifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule event-modifiers-optional

		// Content changing function(s) associated with production(s) of syntax rule event-modifiers-optional

		//
		// Content changing function associated with following production(s)
		// event-modifiers-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_event_modifiers_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// event-modifiers-optional -> event-modifiers

		//

		public void change(event_modifiers p_event_modifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_event_modifiers_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_event_modifiers = p_event_modifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule event-modifiers-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_event_modifiers != null) && m_event_modifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule event-modifiers-optional

		//
		// emit production tree node associated with any production of syntax rule event-modifiers-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_event_modifiers_optional_1:
					// emit syntax tree node associated with production
					// event-modifiers-optional: %empty

				break;
				case production_kind.g_event_modifiers_optional_2:
					// emit syntax tree node associated with production
					// event-modifiers-optional: event-modifiers

					s += m_event_modifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule event-modifiers-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "event_modifiers_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_event_modifiers_optional_1:
					// emit syntax tree node associated with production
					// event-modifiers-optional: %empty

				break;
				case production_kind.g_event_modifiers_optional_2:
					// emit syntax tree node associated with production
					// event-modifiers-optional: event-modifiers

					s += m_event_modifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule event-modifiers-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule event-modifiers-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			event_modifiers_optional.production_kind kind = (event_modifiers_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case event_modifiers_optional.production_kind.g_event_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// event-modifiers-optional: %empty

				break;
				case event_modifiers_optional.production_kind.g_event_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// event-modifiers-optional: event-modifiers

						m_event_modifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_event_modifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule event-modifiers-optional
		//

		public void _init ()
		{
			m_event_modifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule event-modifiers-optional

		// counter of all nodes associated with syntax rule event-modifiers-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule event-modifiers-optional
		[DataMember (Name = "m_event_modifiers")] public event_modifiers m_event_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule event-modifiers-optional

		// delegate function (callback) prototype associated with syntax rule event-modifiers-optional
		public delegate bool event_modifiers_optional_Callback (SyntaxTreeCallbackReason reason, event_modifiers_optional.production_kind kind, event_modifiers_optional p_event_modifiers_optional);

		// event associated with syntax rule event-modifiers-optional
		public event event_modifiers_optional_Callback event_modifiers_optional_Event;

		// event trigger associated with syntax rule event-modifiers-optional
		public bool Raise_event_modifiers_optional_Event (SyntaxTreeCallbackReason reason, event_modifiers_optional.production_kind kind, event_modifiers_optional p_event_modifiers_optional)
		{
			bool? status = event_modifiers_optional_Event?.Invoke (reason, kind, p_event_modifiers_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule event-modifiers-optional
		//
		// traverse syntax tree node associated with any production of syntax rule event-modifiers-optional
		//

		public void Traverse (event_modifiers_optional p_event_modifiers_optional)
		{
			if (p_event_modifiers_optional.isLocked())
				return;
			p_event_modifiers_optional.dolock();
			event_modifiers_optional.production_kind kind = (event_modifiers_optional.production_kind) p_event_modifiers_optional.kind;
			p_event_modifiers_optional.turn_reset ();
			if (Raise_event_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_event_modifiers_optional))
			switch (kind)
			{
				case event_modifiers_optional.production_kind.g_event_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// event-modifiers-optional: %empty

				break;
				case event_modifiers_optional.production_kind.g_event_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// event-modifiers-optional: event-modifiers

					if (Raise_event_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_modifiers_optional))
						Traverse (p_event_modifiers_optional.m_event_modifiers);
					p_event_modifiers_optional.turn_inc ();
					Raise_event_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_event_modifiers_optional);
				break;
			}
			Raise_event_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_event_modifiers_optional);
			p_event_modifiers_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule event-modifiers-optional
		//

		public void TraverseCommon (event_modifiers_optional p_event_modifiers_optional)
		{
			event_modifiers_optional.production_kind kind = (event_modifiers_optional.production_kind) p_event_modifiers_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_event_modifiers_optional))
			switch (kind)
			{
				case event_modifiers_optional.production_kind.g_event_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// event-modifiers-optional: %empty

				break;
				case event_modifiers_optional.production_kind.g_event_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// event-modifiers-optional: event-modifiers

						TraverseCommon (p_event_modifiers_optional.m_event_modifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_event_modifiers_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule event-modifiers-optional

		//
		// create syntax tree node associated with production
		// event-modifiers-optional: %empty

		//

		public event_modifiers_optional event_modifiers_optional_1 ()
		{
			event_modifiers_optional p_event_modifiers_optional_ref = new event_modifiers_optional();
			Raise_event_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_modifiers_optional.production_kind.g_event_modifiers_optional_1, p_event_modifiers_optional_ref);
			return p_event_modifiers_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// event-modifiers-optional: event-modifiers

		//

		public event_modifiers_optional event_modifiers_optional_2 (event_modifiers p_event_modifiers)
		{
			event_modifiers_optional p_event_modifiers_optional_ref = new event_modifiers_optional(p_event_modifiers);
			p_event_modifiers.parent = p_event_modifiers_optional_ref;
			Raise_event_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, event_modifiers_optional.production_kind.g_event_modifiers_optional_2, p_event_modifiers_optional_ref);
			return p_event_modifiers_optional_ref;
		}
		#endregion
	};
}
