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
	// class associated with syntax rule constant-modifiers-optional
	//

	[DataContract]
	public class	constant_modifiers_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constant-modifiers-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constant-modifiers-optional
		{
			g_constant_modifiers_optional_1 = 1,	// %empty

			g_constant_modifiers_optional_2 = 2,	// constant-modifiers

		};
		#endregion
		#region production markers associated with the syntax rule constant-modifiers-optional

		// markers associated with production: constant-modifiers-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: constant-modifiers-optional -> constant-modifiers

		public enum production_marker_2 : ushort
		{
			m_constant_modifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constant-modifiers-optional

		// Constructor declaration(s) associated with production(s) of syntax rule constant-modifiers-optional

		//
		// Constructor associated with the following production(s)
		// constant-modifiers-optional -> %empty

		//

		public constant_modifiers_optional () : base ((uint) ProductionID._constant_modifiers_optional_ID, (uint) production_kind.g_constant_modifiers_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// constant-modifiers-optional -> constant-modifiers

		//

		public constant_modifiers_optional (constant_modifiers p_constant_modifiers) : base ((uint) ProductionID._constant_modifiers_optional_ID, (uint) production_kind.g_constant_modifiers_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constant_modifiers = p_constant_modifiers;
		}

		// Copy constructor

		public constant_modifiers_optional (constant_modifiers_optional p_constant_modifiers_optional) : base (p_constant_modifiers_optional.id, p_constant_modifiers_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constant_modifiers_optional.appInfo;
			switch ((production_kind) p_constant_modifiers_optional.kind)
			{
				case production_kind.g_constant_modifiers_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_constant_modifiers_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constant_modifiers = (p_constant_modifiers_optional.m_constant_modifiers != null) ? new constant_modifiers (p_constant_modifiers_optional.m_constant_modifiers) : null) != null) m_constant_modifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constant_modifiers_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constant_modifiers_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_constant_modifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constant-modifiers-optional

		// Content changing function(s) associated with production(s) of syntax rule constant-modifiers-optional

		//
		// Content changing function associated with following production(s)
		// constant-modifiers-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_modifiers_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constant-modifiers-optional -> constant-modifiers

		//

		public void change(constant_modifiers p_constant_modifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_modifiers_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constant_modifiers = p_constant_modifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constant-modifiers-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_constant_modifiers != null) && m_constant_modifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constant-modifiers-optional

		//
		// emit production tree node associated with any production of syntax rule constant-modifiers-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constant_modifiers_optional_1:
					// emit syntax tree node associated with production
					// constant-modifiers-optional: %empty

				break;
				case production_kind.g_constant_modifiers_optional_2:
					// emit syntax tree node associated with production
					// constant-modifiers-optional: constant-modifiers

					s += m_constant_modifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constant-modifiers-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constant_modifiers_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constant_modifiers_optional_1:
					// emit syntax tree node associated with production
					// constant-modifiers-optional: %empty

				break;
				case production_kind.g_constant_modifiers_optional_2:
					// emit syntax tree node associated with production
					// constant-modifiers-optional: constant-modifiers

					s += m_constant_modifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constant-modifiers-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constant-modifiers-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constant_modifiers_optional.production_kind kind = (constant_modifiers_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constant_modifiers_optional.production_kind.g_constant_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// constant-modifiers-optional: %empty

				break;
				case constant_modifiers_optional.production_kind.g_constant_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// constant-modifiers-optional: constant-modifiers

						m_constant_modifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_constant_modifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constant-modifiers-optional
		//

		public void _init ()
		{
			m_constant_modifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constant-modifiers-optional

		// counter of all nodes associated with syntax rule constant-modifiers-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constant-modifiers-optional
		[DataMember (Name = "m_constant_modifiers")] public constant_modifiers m_constant_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constant-modifiers-optional

		// delegate function (callback) prototype associated with syntax rule constant-modifiers-optional
		public delegate bool constant_modifiers_optional_Callback (SyntaxTreeCallbackReason reason, constant_modifiers_optional.production_kind kind, constant_modifiers_optional p_constant_modifiers_optional);

		// event associated with syntax rule constant-modifiers-optional
		public event constant_modifiers_optional_Callback constant_modifiers_optional_Event;

		// event trigger associated with syntax rule constant-modifiers-optional
		public bool Raise_constant_modifiers_optional_Event (SyntaxTreeCallbackReason reason, constant_modifiers_optional.production_kind kind, constant_modifiers_optional p_constant_modifiers_optional)
		{
			bool? status = constant_modifiers_optional_Event?.Invoke (reason, kind, p_constant_modifiers_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constant-modifiers-optional
		//
		// traverse syntax tree node associated with any production of syntax rule constant-modifiers-optional
		//

		public void Traverse (constant_modifiers_optional p_constant_modifiers_optional)
		{
			if (p_constant_modifiers_optional.isLocked())
				return;
			p_constant_modifiers_optional.dolock();
			constant_modifiers_optional.production_kind kind = (constant_modifiers_optional.production_kind) p_constant_modifiers_optional.kind;
			p_constant_modifiers_optional.turn_reset ();
			if (Raise_constant_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constant_modifiers_optional))
			switch (kind)
			{
				case constant_modifiers_optional.production_kind.g_constant_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// constant-modifiers-optional: %empty

				break;
				case constant_modifiers_optional.production_kind.g_constant_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// constant-modifiers-optional: constant-modifiers

					if (Raise_constant_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_modifiers_optional))
						Traverse (p_constant_modifiers_optional.m_constant_modifiers);
					p_constant_modifiers_optional.turn_inc ();
					Raise_constant_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_modifiers_optional);
				break;
			}
			Raise_constant_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constant_modifiers_optional);
			p_constant_modifiers_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constant-modifiers-optional
		//

		public void TraverseCommon (constant_modifiers_optional p_constant_modifiers_optional)
		{
			constant_modifiers_optional.production_kind kind = (constant_modifiers_optional.production_kind) p_constant_modifiers_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constant_modifiers_optional))
			switch (kind)
			{
				case constant_modifiers_optional.production_kind.g_constant_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// constant-modifiers-optional: %empty

				break;
				case constant_modifiers_optional.production_kind.g_constant_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// constant-modifiers-optional: constant-modifiers

						TraverseCommon (p_constant_modifiers_optional.m_constant_modifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constant_modifiers_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constant-modifiers-optional

		//
		// create syntax tree node associated with production
		// constant-modifiers-optional: %empty

		//

		public constant_modifiers_optional constant_modifiers_optional_1 ()
		{
			constant_modifiers_optional p_constant_modifiers_optional_ref = new constant_modifiers_optional();
			Raise_constant_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_modifiers_optional.production_kind.g_constant_modifiers_optional_1, p_constant_modifiers_optional_ref);
			return p_constant_modifiers_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// constant-modifiers-optional: constant-modifiers

		//

		public constant_modifiers_optional constant_modifiers_optional_2 (constant_modifiers p_constant_modifiers)
		{
			constant_modifiers_optional p_constant_modifiers_optional_ref = new constant_modifiers_optional(p_constant_modifiers);
			p_constant_modifiers.parent = p_constant_modifiers_optional_ref;
			Raise_constant_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_modifiers_optional.production_kind.g_constant_modifiers_optional_2, p_constant_modifiers_optional_ref);
			return p_constant_modifiers_optional_ref;
		}
		#endregion
	};
}
