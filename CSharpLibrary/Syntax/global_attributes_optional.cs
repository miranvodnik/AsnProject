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
	// class associated with syntax rule global-attributes-optional
	//

	[DataContract]
	public class	global_attributes_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule global-attributes-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule global-attributes-optional
		{
			g_global_attributes_optional_1 = 1,	// %empty

			g_global_attributes_optional_2 = 2,	// global-attributes

		};
		#endregion
		#region production markers associated with the syntax rule global-attributes-optional

		// markers associated with production: global-attributes-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: global-attributes-optional -> global-attributes

		public enum production_marker_2 : ushort
		{
			m_global_attributes,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule global-attributes-optional

		// Constructor declaration(s) associated with production(s) of syntax rule global-attributes-optional

		//
		// Constructor associated with the following production(s)
		// global-attributes-optional -> %empty

		//

		public global_attributes_optional () : base ((uint) ProductionID._global_attributes_optional_ID, (uint) production_kind.g_global_attributes_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// global-attributes-optional -> global-attributes

		//

		public global_attributes_optional (global_attributes p_global_attributes) : base ((uint) ProductionID._global_attributes_optional_ID, (uint) production_kind.g_global_attributes_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_global_attributes = p_global_attributes;
		}

		// Copy constructor

		public global_attributes_optional (global_attributes_optional p_global_attributes_optional) : base (p_global_attributes_optional.id, p_global_attributes_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_global_attributes_optional.appInfo;
			switch ((production_kind) p_global_attributes_optional.kind)
			{
				case production_kind.g_global_attributes_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_global_attributes_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_global_attributes = (p_global_attributes_optional.m_global_attributes != null) ? new global_attributes (p_global_attributes_optional.m_global_attributes) : null) != null) m_global_attributes.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "global_attributes_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new global_attributes_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_global_attributes?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule global-attributes-optional

		// Content changing function(s) associated with production(s) of syntax rule global-attributes-optional

		//
		// Content changing function associated with following production(s)
		// global-attributes-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_global_attributes_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// global-attributes-optional -> global-attributes

		//

		public void change(global_attributes p_global_attributes)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_attributes_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_global_attributes = p_global_attributes;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule global-attributes-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_global_attributes != null) && m_global_attributes.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule global-attributes-optional

		//
		// emit production tree node associated with any production of syntax rule global-attributes-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_global_attributes_optional_1:
					// emit syntax tree node associated with production
					// global-attributes-optional: %empty

				break;
				case production_kind.g_global_attributes_optional_2:
					// emit syntax tree node associated with production
					// global-attributes-optional: global-attributes

					s += m_global_attributes.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule global-attributes-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "global_attributes_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_global_attributes_optional_1:
					// emit syntax tree node associated with production
					// global-attributes-optional: %empty

				break;
				case production_kind.g_global_attributes_optional_2:
					// emit syntax tree node associated with production
					// global-attributes-optional: global-attributes

					s += m_global_attributes.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule global-attributes-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule global-attributes-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			global_attributes_optional.production_kind kind = (global_attributes_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case global_attributes_optional.production_kind.g_global_attributes_optional_1:
					// traverse syntax tree node associated with production
					// global-attributes-optional: %empty

				break;
				case global_attributes_optional.production_kind.g_global_attributes_optional_2:
					// traverse syntax tree node associated with production
					// global-attributes-optional: global-attributes

						m_global_attributes.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_global_attributes?.reparent (this);
		}

		//
		// initialize object associated with syntax rule global-attributes-optional
		//

		public void _init ()
		{
			m_global_attributes = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule global-attributes-optional

		// counter of all nodes associated with syntax rule global-attributes-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule global-attributes-optional
		[DataMember (Name = "m_global_attributes")] public global_attributes m_global_attributes { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule global-attributes-optional

		// delegate function (callback) prototype associated with syntax rule global-attributes-optional
		public delegate bool global_attributes_optional_Callback (SyntaxTreeCallbackReason reason, global_attributes_optional.production_kind kind, global_attributes_optional p_global_attributes_optional);

		// event associated with syntax rule global-attributes-optional
		public event global_attributes_optional_Callback global_attributes_optional_Event;

		// event trigger associated with syntax rule global-attributes-optional
		public bool Raise_global_attributes_optional_Event (SyntaxTreeCallbackReason reason, global_attributes_optional.production_kind kind, global_attributes_optional p_global_attributes_optional)
		{
			bool? status = global_attributes_optional_Event?.Invoke (reason, kind, p_global_attributes_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule global-attributes-optional
		//
		// traverse syntax tree node associated with any production of syntax rule global-attributes-optional
		//

		public void Traverse (global_attributes_optional p_global_attributes_optional)
		{
			if (p_global_attributes_optional.isLocked())
				return;
			p_global_attributes_optional.dolock();
			global_attributes_optional.production_kind kind = (global_attributes_optional.production_kind) p_global_attributes_optional.kind;
			p_global_attributes_optional.turn_reset ();
			if (Raise_global_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_global_attributes_optional))
			switch (kind)
			{
				case global_attributes_optional.production_kind.g_global_attributes_optional_1:
					// traverse syntax tree node associated with production
					// global-attributes-optional: %empty

				break;
				case global_attributes_optional.production_kind.g_global_attributes_optional_2:
					// traverse syntax tree node associated with production
					// global-attributes-optional: global-attributes

					if (Raise_global_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attributes_optional))
						Traverse (p_global_attributes_optional.m_global_attributes);
					p_global_attributes_optional.turn_inc ();
					Raise_global_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_global_attributes_optional);
				break;
			}
			Raise_global_attributes_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_global_attributes_optional);
			p_global_attributes_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule global-attributes-optional
		//

		public void TraverseCommon (global_attributes_optional p_global_attributes_optional)
		{
			global_attributes_optional.production_kind kind = (global_attributes_optional.production_kind) p_global_attributes_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_global_attributes_optional))
			switch (kind)
			{
				case global_attributes_optional.production_kind.g_global_attributes_optional_1:
					// traverse syntax tree node associated with production
					// global-attributes-optional: %empty

				break;
				case global_attributes_optional.production_kind.g_global_attributes_optional_2:
					// traverse syntax tree node associated with production
					// global-attributes-optional: global-attributes

						TraverseCommon (p_global_attributes_optional.m_global_attributes);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_global_attributes_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule global-attributes-optional

		//
		// create syntax tree node associated with production
		// global-attributes-optional: %empty

		//

		public global_attributes_optional global_attributes_optional_1 ()
		{
			global_attributes_optional p_global_attributes_optional_ref = new global_attributes_optional();
			Raise_global_attributes_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_attributes_optional.production_kind.g_global_attributes_optional_1, p_global_attributes_optional_ref);
			return p_global_attributes_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// global-attributes-optional: global-attributes

		//

		public global_attributes_optional global_attributes_optional_2 (global_attributes p_global_attributes)
		{
			global_attributes_optional p_global_attributes_optional_ref = new global_attributes_optional(p_global_attributes);
			p_global_attributes.parent = p_global_attributes_optional_ref;
			Raise_global_attributes_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_attributes_optional.production_kind.g_global_attributes_optional_2, p_global_attributes_optional_ref);
			return p_global_attributes_optional_ref;
		}
		#endregion
	};
}
