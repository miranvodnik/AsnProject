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
	// class associated with syntax rule delegate-modifiers-optional
	//

	[DataContract]
	public class	delegate_modifiers_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule delegate-modifiers-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule delegate-modifiers-optional
		{
			g_delegate_modifiers_optional_1 = 1,	// %empty

			g_delegate_modifiers_optional_2 = 2,	// delegate-modifiers

		};
		#endregion
		#region production markers associated with the syntax rule delegate-modifiers-optional

		// markers associated with production: delegate-modifiers-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: delegate-modifiers-optional -> delegate-modifiers

		public enum production_marker_2 : ushort
		{
			m_delegate_modifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule delegate-modifiers-optional

		// Constructor declaration(s) associated with production(s) of syntax rule delegate-modifiers-optional

		//
		// Constructor associated with the following production(s)
		// delegate-modifiers-optional -> %empty

		//

		public delegate_modifiers_optional () : base ((uint) ProductionID._delegate_modifiers_optional_ID, (uint) production_kind.g_delegate_modifiers_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// delegate-modifiers-optional -> delegate-modifiers

		//

		public delegate_modifiers_optional (delegate_modifiers p_delegate_modifiers) : base ((uint) ProductionID._delegate_modifiers_optional_ID, (uint) production_kind.g_delegate_modifiers_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_delegate_modifiers = p_delegate_modifiers;
		}

		// Copy constructor

		public delegate_modifiers_optional (delegate_modifiers_optional p_delegate_modifiers_optional) : base (p_delegate_modifiers_optional.id, p_delegate_modifiers_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_delegate_modifiers_optional.appInfo;
			switch ((production_kind) p_delegate_modifiers_optional.kind)
			{
				case production_kind.g_delegate_modifiers_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_delegate_modifiers_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_delegate_modifiers = (p_delegate_modifiers_optional.m_delegate_modifiers != null) ? new delegate_modifiers (p_delegate_modifiers_optional.m_delegate_modifiers) : null) != null) m_delegate_modifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "delegate_modifiers_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new delegate_modifiers_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_delegate_modifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule delegate-modifiers-optional

		// Content changing function(s) associated with production(s) of syntax rule delegate-modifiers-optional

		//
		// Content changing function associated with following production(s)
		// delegate-modifiers-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_delegate_modifiers_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// delegate-modifiers-optional -> delegate-modifiers

		//

		public void change(delegate_modifiers p_delegate_modifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_delegate_modifiers_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_delegate_modifiers = p_delegate_modifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule delegate-modifiers-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_delegate_modifiers != null) && m_delegate_modifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule delegate-modifiers-optional

		//
		// emit production tree node associated with any production of syntax rule delegate-modifiers-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_delegate_modifiers_optional_1:
					// emit syntax tree node associated with production
					// delegate-modifiers-optional: %empty

				break;
				case production_kind.g_delegate_modifiers_optional_2:
					// emit syntax tree node associated with production
					// delegate-modifiers-optional: delegate-modifiers

					s += m_delegate_modifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule delegate-modifiers-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "delegate_modifiers_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_delegate_modifiers_optional_1:
					// emit syntax tree node associated with production
					// delegate-modifiers-optional: %empty

				break;
				case production_kind.g_delegate_modifiers_optional_2:
					// emit syntax tree node associated with production
					// delegate-modifiers-optional: delegate-modifiers

					s += m_delegate_modifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule delegate-modifiers-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-modifiers-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			delegate_modifiers_optional.production_kind kind = (delegate_modifiers_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// delegate-modifiers-optional: %empty

				break;
				case delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// delegate-modifiers-optional: delegate-modifiers

						m_delegate_modifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_delegate_modifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule delegate-modifiers-optional
		//

		public void _init ()
		{
			m_delegate_modifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule delegate-modifiers-optional

		// counter of all nodes associated with syntax rule delegate-modifiers-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule delegate-modifiers-optional
		[DataMember (Name = "m_delegate_modifiers")] public delegate_modifiers m_delegate_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule delegate-modifiers-optional

		// delegate function (callback) prototype associated with syntax rule delegate-modifiers-optional
		public delegate bool delegate_modifiers_optional_Callback (SyntaxTreeCallbackReason reason, delegate_modifiers_optional.production_kind kind, delegate_modifiers_optional p_delegate_modifiers_optional);

		// event associated with syntax rule delegate-modifiers-optional
		public event delegate_modifiers_optional_Callback delegate_modifiers_optional_Event;

		// event trigger associated with syntax rule delegate-modifiers-optional
		public bool Raise_delegate_modifiers_optional_Event (SyntaxTreeCallbackReason reason, delegate_modifiers_optional.production_kind kind, delegate_modifiers_optional p_delegate_modifiers_optional)
		{
			bool? status = delegate_modifiers_optional_Event?.Invoke (reason, kind, p_delegate_modifiers_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule delegate-modifiers-optional
		//
		// traverse syntax tree node associated with any production of syntax rule delegate-modifiers-optional
		//

		public void Traverse (delegate_modifiers_optional p_delegate_modifiers_optional)
		{
			if (p_delegate_modifiers_optional.isLocked())
				return;
			p_delegate_modifiers_optional.dolock();
			delegate_modifiers_optional.production_kind kind = (delegate_modifiers_optional.production_kind) p_delegate_modifiers_optional.kind;
			p_delegate_modifiers_optional.turn_reset ();
			if (Raise_delegate_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_delegate_modifiers_optional))
			switch (kind)
			{
				case delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// delegate-modifiers-optional: %empty

				break;
				case delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// delegate-modifiers-optional: delegate-modifiers

					if (Raise_delegate_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_modifiers_optional))
						Traverse (p_delegate_modifiers_optional.m_delegate_modifiers);
					p_delegate_modifiers_optional.turn_inc ();
					Raise_delegate_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_delegate_modifiers_optional);
				break;
			}
			Raise_delegate_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_delegate_modifiers_optional);
			p_delegate_modifiers_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule delegate-modifiers-optional
		//

		public void TraverseCommon (delegate_modifiers_optional p_delegate_modifiers_optional)
		{
			delegate_modifiers_optional.production_kind kind = (delegate_modifiers_optional.production_kind) p_delegate_modifiers_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_delegate_modifiers_optional))
			switch (kind)
			{
				case delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// delegate-modifiers-optional: %empty

				break;
				case delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// delegate-modifiers-optional: delegate-modifiers

						TraverseCommon (p_delegate_modifiers_optional.m_delegate_modifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_delegate_modifiers_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule delegate-modifiers-optional

		//
		// create syntax tree node associated with production
		// delegate-modifiers-optional: %empty

		//

		public delegate_modifiers_optional delegate_modifiers_optional_1 ()
		{
			delegate_modifiers_optional p_delegate_modifiers_optional_ref = new delegate_modifiers_optional();
			Raise_delegate_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_1, p_delegate_modifiers_optional_ref);
			return p_delegate_modifiers_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// delegate-modifiers-optional: delegate-modifiers

		//

		public delegate_modifiers_optional delegate_modifiers_optional_2 (delegate_modifiers p_delegate_modifiers)
		{
			delegate_modifiers_optional p_delegate_modifiers_optional_ref = new delegate_modifiers_optional(p_delegate_modifiers);
			p_delegate_modifiers.parent = p_delegate_modifiers_optional_ref;
			Raise_delegate_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, delegate_modifiers_optional.production_kind.g_delegate_modifiers_optional_2, p_delegate_modifiers_optional_ref);
			return p_delegate_modifiers_optional_ref;
		}
		#endregion
	};
}
