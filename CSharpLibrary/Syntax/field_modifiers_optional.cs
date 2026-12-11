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
	// class associated with syntax rule field-modifiers-optional
	//

	[DataContract]
	public class	field_modifiers_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule field-modifiers-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule field-modifiers-optional
		{
			g_field_modifiers_optional_1 = 1,	// %empty

			g_field_modifiers_optional_2 = 2,	// field-modifiers

		};
		#endregion
		#region production markers associated with the syntax rule field-modifiers-optional

		// markers associated with production: field-modifiers-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: field-modifiers-optional -> field-modifiers

		public enum production_marker_2 : ushort
		{
			m_field_modifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule field-modifiers-optional

		// Constructor declaration(s) associated with production(s) of syntax rule field-modifiers-optional

		//
		// Constructor associated with the following production(s)
		// field-modifiers-optional -> %empty

		//

		public field_modifiers_optional () : base ((uint) ProductionID._field_modifiers_optional_ID, (uint) production_kind.g_field_modifiers_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// field-modifiers-optional -> field-modifiers

		//

		public field_modifiers_optional (field_modifiers p_field_modifiers) : base ((uint) ProductionID._field_modifiers_optional_ID, (uint) production_kind.g_field_modifiers_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_field_modifiers = p_field_modifiers;
		}

		// Copy constructor

		public field_modifiers_optional (field_modifiers_optional p_field_modifiers_optional) : base (p_field_modifiers_optional.id, p_field_modifiers_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_field_modifiers_optional.appInfo;
			switch ((production_kind) p_field_modifiers_optional.kind)
			{
				case production_kind.g_field_modifiers_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_field_modifiers_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_field_modifiers = (p_field_modifiers_optional.m_field_modifiers != null) ? new field_modifiers (p_field_modifiers_optional.m_field_modifiers) : null) != null) m_field_modifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "field_modifiers_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new field_modifiers_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_field_modifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule field-modifiers-optional

		// Content changing function(s) associated with production(s) of syntax rule field-modifiers-optional

		//
		// Content changing function associated with following production(s)
		// field-modifiers-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_field_modifiers_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// field-modifiers-optional -> field-modifiers

		//

		public void change(field_modifiers p_field_modifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_field_modifiers_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_field_modifiers = p_field_modifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule field-modifiers-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_field_modifiers != null) && m_field_modifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule field-modifiers-optional

		//
		// emit production tree node associated with any production of syntax rule field-modifiers-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_field_modifiers_optional_1:
					// emit syntax tree node associated with production
					// field-modifiers-optional: %empty

				break;
				case production_kind.g_field_modifiers_optional_2:
					// emit syntax tree node associated with production
					// field-modifiers-optional: field-modifiers

					s += m_field_modifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule field-modifiers-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "field_modifiers_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_field_modifiers_optional_1:
					// emit syntax tree node associated with production
					// field-modifiers-optional: %empty

				break;
				case production_kind.g_field_modifiers_optional_2:
					// emit syntax tree node associated with production
					// field-modifiers-optional: field-modifiers

					s += m_field_modifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule field-modifiers-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule field-modifiers-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			field_modifiers_optional.production_kind kind = (field_modifiers_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case field_modifiers_optional.production_kind.g_field_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// field-modifiers-optional: %empty

				break;
				case field_modifiers_optional.production_kind.g_field_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// field-modifiers-optional: field-modifiers

						m_field_modifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_field_modifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule field-modifiers-optional
		//

		public void _init ()
		{
			m_field_modifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule field-modifiers-optional

		// counter of all nodes associated with syntax rule field-modifiers-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule field-modifiers-optional
		[DataMember (Name = "m_field_modifiers")] public field_modifiers m_field_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule field-modifiers-optional

		// delegate function (callback) prototype associated with syntax rule field-modifiers-optional
		public delegate bool field_modifiers_optional_Callback (SyntaxTreeCallbackReason reason, field_modifiers_optional.production_kind kind, field_modifiers_optional p_field_modifiers_optional);

		// event associated with syntax rule field-modifiers-optional
		public event field_modifiers_optional_Callback field_modifiers_optional_Event;

		// event trigger associated with syntax rule field-modifiers-optional
		public bool Raise_field_modifiers_optional_Event (SyntaxTreeCallbackReason reason, field_modifiers_optional.production_kind kind, field_modifiers_optional p_field_modifiers_optional)
		{
			bool? status = field_modifiers_optional_Event?.Invoke (reason, kind, p_field_modifiers_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule field-modifiers-optional
		//
		// traverse syntax tree node associated with any production of syntax rule field-modifiers-optional
		//

		public void Traverse (field_modifiers_optional p_field_modifiers_optional)
		{
			if (p_field_modifiers_optional.isLocked())
				return;
			p_field_modifiers_optional.dolock();
			field_modifiers_optional.production_kind kind = (field_modifiers_optional.production_kind) p_field_modifiers_optional.kind;
			p_field_modifiers_optional.turn_reset ();
			if (Raise_field_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_field_modifiers_optional))
			switch (kind)
			{
				case field_modifiers_optional.production_kind.g_field_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// field-modifiers-optional: %empty

				break;
				case field_modifiers_optional.production_kind.g_field_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// field-modifiers-optional: field-modifiers

					if (Raise_field_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_modifiers_optional))
						Traverse (p_field_modifiers_optional.m_field_modifiers);
					p_field_modifiers_optional.turn_inc ();
					Raise_field_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_field_modifiers_optional);
				break;
			}
			Raise_field_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_field_modifiers_optional);
			p_field_modifiers_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule field-modifiers-optional
		//

		public void TraverseCommon (field_modifiers_optional p_field_modifiers_optional)
		{
			field_modifiers_optional.production_kind kind = (field_modifiers_optional.production_kind) p_field_modifiers_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_field_modifiers_optional))
			switch (kind)
			{
				case field_modifiers_optional.production_kind.g_field_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// field-modifiers-optional: %empty

				break;
				case field_modifiers_optional.production_kind.g_field_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// field-modifiers-optional: field-modifiers

						TraverseCommon (p_field_modifiers_optional.m_field_modifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_field_modifiers_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule field-modifiers-optional

		//
		// create syntax tree node associated with production
		// field-modifiers-optional: %empty

		//

		public field_modifiers_optional field_modifiers_optional_1 ()
		{
			field_modifiers_optional p_field_modifiers_optional_ref = new field_modifiers_optional();
			Raise_field_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifiers_optional.production_kind.g_field_modifiers_optional_1, p_field_modifiers_optional_ref);
			return p_field_modifiers_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// field-modifiers-optional: field-modifiers

		//

		public field_modifiers_optional field_modifiers_optional_2 (field_modifiers p_field_modifiers)
		{
			field_modifiers_optional p_field_modifiers_optional_ref = new field_modifiers_optional(p_field_modifiers);
			p_field_modifiers.parent = p_field_modifiers_optional_ref;
			Raise_field_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, field_modifiers_optional.production_kind.g_field_modifiers_optional_2, p_field_modifiers_optional_ref);
			return p_field_modifiers_optional_ref;
		}
		#endregion
	};
}
