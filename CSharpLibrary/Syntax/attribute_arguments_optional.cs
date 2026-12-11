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
	// class associated with syntax rule attribute-arguments-optional
	//

	[DataContract]
	public class	attribute_arguments_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-arguments-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-arguments-optional
		{
			g_attribute_arguments_optional_1 = 1,	// %empty

			g_attribute_arguments_optional_2 = 2,	// attribute-arguments

		};
		#endregion
		#region production markers associated with the syntax rule attribute-arguments-optional

		// markers associated with production: attribute-arguments-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: attribute-arguments-optional -> attribute-arguments

		public enum production_marker_2 : ushort
		{
			m_attribute_arguments,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-arguments-optional

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-arguments-optional

		//
		// Constructor associated with the following production(s)
		// attribute-arguments-optional -> %empty

		//

		public attribute_arguments_optional () : base ((uint) ProductionID._attribute_arguments_optional_ID, (uint) production_kind.g_attribute_arguments_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// attribute-arguments-optional -> attribute-arguments

		//

		public attribute_arguments_optional (attribute_arguments p_attribute_arguments) : base ((uint) ProductionID._attribute_arguments_optional_ID, (uint) production_kind.g_attribute_arguments_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_attribute_arguments = p_attribute_arguments;
		}

		// Copy constructor

		public attribute_arguments_optional (attribute_arguments_optional p_attribute_arguments_optional) : base (p_attribute_arguments_optional.id, p_attribute_arguments_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_arguments_optional.appInfo;
			switch ((production_kind) p_attribute_arguments_optional.kind)
			{
				case production_kind.g_attribute_arguments_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_attribute_arguments_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_attribute_arguments = (p_attribute_arguments_optional.m_attribute_arguments != null) ? new attribute_arguments (p_attribute_arguments_optional.m_attribute_arguments) : null) != null) m_attribute_arguments.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_arguments_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_arguments_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attribute_arguments?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-arguments-optional

		// Content changing function(s) associated with production(s) of syntax rule attribute-arguments-optional

		//
		// Content changing function associated with following production(s)
		// attribute-arguments-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_arguments_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attribute-arguments-optional -> attribute-arguments

		//

		public void change(attribute_arguments p_attribute_arguments)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_arguments_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_attribute_arguments = p_attribute_arguments;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-arguments-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attribute_arguments != null) && m_attribute_arguments.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-arguments-optional

		//
		// emit production tree node associated with any production of syntax rule attribute-arguments-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_arguments_optional_1:
					// emit syntax tree node associated with production
					// attribute-arguments-optional: %empty

				break;
				case production_kind.g_attribute_arguments_optional_2:
					// emit syntax tree node associated with production
					// attribute-arguments-optional: attribute-arguments

					s += m_attribute_arguments.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-arguments-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute_arguments_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_arguments_optional_1:
					// emit syntax tree node associated with production
					// attribute-arguments-optional: %empty

				break;
				case production_kind.g_attribute_arguments_optional_2:
					// emit syntax tree node associated with production
					// attribute-arguments-optional: attribute-arguments

					s += m_attribute_arguments.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-arguments-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-arguments-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute_arguments_optional.production_kind kind = (attribute_arguments_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute_arguments_optional.production_kind.g_attribute_arguments_optional_1:
					// traverse syntax tree node associated with production
					// attribute-arguments-optional: %empty

				break;
				case attribute_arguments_optional.production_kind.g_attribute_arguments_optional_2:
					// traverse syntax tree node associated with production
					// attribute-arguments-optional: attribute-arguments

						m_attribute_arguments.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attribute_arguments?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute-arguments-optional
		//

		public void _init ()
		{
			m_attribute_arguments = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-arguments-optional

		// counter of all nodes associated with syntax rule attribute-arguments-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-arguments-optional
		[DataMember (Name = "m_attribute_arguments")] public attribute_arguments m_attribute_arguments { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-arguments-optional

		// delegate function (callback) prototype associated with syntax rule attribute-arguments-optional
		public delegate bool attribute_arguments_optional_Callback (SyntaxTreeCallbackReason reason, attribute_arguments_optional.production_kind kind, attribute_arguments_optional p_attribute_arguments_optional);

		// event associated with syntax rule attribute-arguments-optional
		public event attribute_arguments_optional_Callback attribute_arguments_optional_Event;

		// event trigger associated with syntax rule attribute-arguments-optional
		public bool Raise_attribute_arguments_optional_Event (SyntaxTreeCallbackReason reason, attribute_arguments_optional.production_kind kind, attribute_arguments_optional p_attribute_arguments_optional)
		{
			bool? status = attribute_arguments_optional_Event?.Invoke (reason, kind, p_attribute_arguments_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-arguments-optional
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-arguments-optional
		//

		public void Traverse (attribute_arguments_optional p_attribute_arguments_optional)
		{
			if (p_attribute_arguments_optional.isLocked())
				return;
			p_attribute_arguments_optional.dolock();
			attribute_arguments_optional.production_kind kind = (attribute_arguments_optional.production_kind) p_attribute_arguments_optional.kind;
			p_attribute_arguments_optional.turn_reset ();
			if (Raise_attribute_arguments_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute_arguments_optional))
			switch (kind)
			{
				case attribute_arguments_optional.production_kind.g_attribute_arguments_optional_1:
					// traverse syntax tree node associated with production
					// attribute-arguments-optional: %empty

				break;
				case attribute_arguments_optional.production_kind.g_attribute_arguments_optional_2:
					// traverse syntax tree node associated with production
					// attribute-arguments-optional: attribute-arguments

					if (Raise_attribute_arguments_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments_optional))
						Traverse (p_attribute_arguments_optional.m_attribute_arguments);
					p_attribute_arguments_optional.turn_inc ();
					Raise_attribute_arguments_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_arguments_optional);
				break;
			}
			Raise_attribute_arguments_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute_arguments_optional);
			p_attribute_arguments_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-arguments-optional
		//

		public void TraverseCommon (attribute_arguments_optional p_attribute_arguments_optional)
		{
			attribute_arguments_optional.production_kind kind = (attribute_arguments_optional.production_kind) p_attribute_arguments_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute_arguments_optional))
			switch (kind)
			{
				case attribute_arguments_optional.production_kind.g_attribute_arguments_optional_1:
					// traverse syntax tree node associated with production
					// attribute-arguments-optional: %empty

				break;
				case attribute_arguments_optional.production_kind.g_attribute_arguments_optional_2:
					// traverse syntax tree node associated with production
					// attribute-arguments-optional: attribute-arguments

						TraverseCommon (p_attribute_arguments_optional.m_attribute_arguments);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute_arguments_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-arguments-optional

		//
		// create syntax tree node associated with production
		// attribute-arguments-optional: %empty

		//

		public attribute_arguments_optional attribute_arguments_optional_1 ()
		{
			attribute_arguments_optional p_attribute_arguments_optional_ref = new attribute_arguments_optional();
			Raise_attribute_arguments_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_arguments_optional.production_kind.g_attribute_arguments_optional_1, p_attribute_arguments_optional_ref);
			return p_attribute_arguments_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// attribute-arguments-optional: attribute-arguments

		//

		public attribute_arguments_optional attribute_arguments_optional_2 (attribute_arguments p_attribute_arguments)
		{
			attribute_arguments_optional p_attribute_arguments_optional_ref = new attribute_arguments_optional(p_attribute_arguments);
			p_attribute_arguments.parent = p_attribute_arguments_optional_ref;
			Raise_attribute_arguments_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_arguments_optional.production_kind.g_attribute_arguments_optional_2, p_attribute_arguments_optional_ref);
			return p_attribute_arguments_optional_ref;
		}
		#endregion
	};
}
