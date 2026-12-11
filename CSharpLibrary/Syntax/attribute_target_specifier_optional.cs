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
	// class associated with syntax rule attribute-target-specifier-optional
	//

	[DataContract]
	public class	attribute_target_specifier_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-target-specifier-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-target-specifier-optional
		{
			g_attribute_target_specifier_optional_1 = 1,	// %empty

			g_attribute_target_specifier_optional_2 = 2,	// attribute-target-specifier

		};
		#endregion
		#region production markers associated with the syntax rule attribute-target-specifier-optional

		// markers associated with production: attribute-target-specifier-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: attribute-target-specifier-optional -> attribute-target-specifier

		public enum production_marker_2 : ushort
		{
			m_attribute_target_specifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-target-specifier-optional

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-target-specifier-optional

		//
		// Constructor associated with the following production(s)
		// attribute-target-specifier-optional -> %empty

		//

		public attribute_target_specifier_optional () : base ((uint) ProductionID._attribute_target_specifier_optional_ID, (uint) production_kind.g_attribute_target_specifier_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// attribute-target-specifier-optional -> attribute-target-specifier

		//

		public attribute_target_specifier_optional (attribute_target_specifier p_attribute_target_specifier) : base ((uint) ProductionID._attribute_target_specifier_optional_ID, (uint) production_kind.g_attribute_target_specifier_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_attribute_target_specifier = p_attribute_target_specifier;
		}

		// Copy constructor

		public attribute_target_specifier_optional (attribute_target_specifier_optional p_attribute_target_specifier_optional) : base (p_attribute_target_specifier_optional.id, p_attribute_target_specifier_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_target_specifier_optional.appInfo;
			switch ((production_kind) p_attribute_target_specifier_optional.kind)
			{
				case production_kind.g_attribute_target_specifier_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_attribute_target_specifier_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_attribute_target_specifier = (p_attribute_target_specifier_optional.m_attribute_target_specifier != null) ? new attribute_target_specifier (p_attribute_target_specifier_optional.m_attribute_target_specifier) : null) != null) m_attribute_target_specifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_target_specifier_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_target_specifier_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attribute_target_specifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-target-specifier-optional

		// Content changing function(s) associated with production(s) of syntax rule attribute-target-specifier-optional

		//
		// Content changing function associated with following production(s)
		// attribute-target-specifier-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_target_specifier_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attribute-target-specifier-optional -> attribute-target-specifier

		//

		public void change(attribute_target_specifier p_attribute_target_specifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_target_specifier_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_attribute_target_specifier = p_attribute_target_specifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-target-specifier-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attribute_target_specifier != null) && m_attribute_target_specifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-target-specifier-optional

		//
		// emit production tree node associated with any production of syntax rule attribute-target-specifier-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_target_specifier_optional_1:
					// emit syntax tree node associated with production
					// attribute-target-specifier-optional: %empty

				break;
				case production_kind.g_attribute_target_specifier_optional_2:
					// emit syntax tree node associated with production
					// attribute-target-specifier-optional: attribute-target-specifier

					s += m_attribute_target_specifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-target-specifier-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute_target_specifier_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_target_specifier_optional_1:
					// emit syntax tree node associated with production
					// attribute-target-specifier-optional: %empty

				break;
				case production_kind.g_attribute_target_specifier_optional_2:
					// emit syntax tree node associated with production
					// attribute-target-specifier-optional: attribute-target-specifier

					s += m_attribute_target_specifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-target-specifier-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-target-specifier-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute_target_specifier_optional.production_kind kind = (attribute_target_specifier_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_1:
					// traverse syntax tree node associated with production
					// attribute-target-specifier-optional: %empty

				break;
				case attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_2:
					// traverse syntax tree node associated with production
					// attribute-target-specifier-optional: attribute-target-specifier

						m_attribute_target_specifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attribute_target_specifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute-target-specifier-optional
		//

		public void _init ()
		{
			m_attribute_target_specifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-target-specifier-optional

		// counter of all nodes associated with syntax rule attribute-target-specifier-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-target-specifier-optional
		[DataMember (Name = "m_attribute_target_specifier")] public attribute_target_specifier m_attribute_target_specifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-target-specifier-optional

		// delegate function (callback) prototype associated with syntax rule attribute-target-specifier-optional
		public delegate bool attribute_target_specifier_optional_Callback (SyntaxTreeCallbackReason reason, attribute_target_specifier_optional.production_kind kind, attribute_target_specifier_optional p_attribute_target_specifier_optional);

		// event associated with syntax rule attribute-target-specifier-optional
		public event attribute_target_specifier_optional_Callback attribute_target_specifier_optional_Event;

		// event trigger associated with syntax rule attribute-target-specifier-optional
		public bool Raise_attribute_target_specifier_optional_Event (SyntaxTreeCallbackReason reason, attribute_target_specifier_optional.production_kind kind, attribute_target_specifier_optional p_attribute_target_specifier_optional)
		{
			bool? status = attribute_target_specifier_optional_Event?.Invoke (reason, kind, p_attribute_target_specifier_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-target-specifier-optional
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-target-specifier-optional
		//

		public void Traverse (attribute_target_specifier_optional p_attribute_target_specifier_optional)
		{
			if (p_attribute_target_specifier_optional.isLocked())
				return;
			p_attribute_target_specifier_optional.dolock();
			attribute_target_specifier_optional.production_kind kind = (attribute_target_specifier_optional.production_kind) p_attribute_target_specifier_optional.kind;
			p_attribute_target_specifier_optional.turn_reset ();
			if (Raise_attribute_target_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute_target_specifier_optional))
			switch (kind)
			{
				case attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_1:
					// traverse syntax tree node associated with production
					// attribute-target-specifier-optional: %empty

				break;
				case attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_2:
					// traverse syntax tree node associated with production
					// attribute-target-specifier-optional: attribute-target-specifier

					if (Raise_attribute_target_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_target_specifier_optional))
						Traverse (p_attribute_target_specifier_optional.m_attribute_target_specifier);
					p_attribute_target_specifier_optional.turn_inc ();
					Raise_attribute_target_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_target_specifier_optional);
				break;
			}
			Raise_attribute_target_specifier_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute_target_specifier_optional);
			p_attribute_target_specifier_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-target-specifier-optional
		//

		public void TraverseCommon (attribute_target_specifier_optional p_attribute_target_specifier_optional)
		{
			attribute_target_specifier_optional.production_kind kind = (attribute_target_specifier_optional.production_kind) p_attribute_target_specifier_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute_target_specifier_optional))
			switch (kind)
			{
				case attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_1:
					// traverse syntax tree node associated with production
					// attribute-target-specifier-optional: %empty

				break;
				case attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_2:
					// traverse syntax tree node associated with production
					// attribute-target-specifier-optional: attribute-target-specifier

						TraverseCommon (p_attribute_target_specifier_optional.m_attribute_target_specifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute_target_specifier_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-target-specifier-optional

		//
		// create syntax tree node associated with production
		// attribute-target-specifier-optional: %empty

		//

		public attribute_target_specifier_optional attribute_target_specifier_optional_1 ()
		{
			attribute_target_specifier_optional p_attribute_target_specifier_optional_ref = new attribute_target_specifier_optional();
			Raise_attribute_target_specifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_1, p_attribute_target_specifier_optional_ref);
			return p_attribute_target_specifier_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// attribute-target-specifier-optional: attribute-target-specifier

		//

		public attribute_target_specifier_optional attribute_target_specifier_optional_2 (attribute_target_specifier p_attribute_target_specifier)
		{
			attribute_target_specifier_optional p_attribute_target_specifier_optional_ref = new attribute_target_specifier_optional(p_attribute_target_specifier);
			p_attribute_target_specifier.parent = p_attribute_target_specifier_optional_ref;
			Raise_attribute_target_specifier_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_target_specifier_optional.production_kind.g_attribute_target_specifier_optional_2, p_attribute_target_specifier_optional_ref);
			return p_attribute_target_specifier_optional_ref;
		}
		#endregion
	};
}
